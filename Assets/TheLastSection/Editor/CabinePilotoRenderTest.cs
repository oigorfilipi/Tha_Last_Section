using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TheLastSection.EditorTools
{
    internal static class CabinePilotoRenderTest
    {
        private const int Width = 640;
        private const int Height = 360;

        internal static void Run(GameObject present, GameObject past)
        {
            var previousQuality = QualitySettings.GetQualityLevel();
            var presentWasActive = present.activeSelf;
            var pastWasActive = past.activeSelf;
            var folder = Path.Combine("Logs", $"CabinePiloto-{DateTime.Now:yyyyMMdd-HHmmss}");
            Directory.CreateDirectory(folder);
            var log = Path.Combine(folder, "renderizacao.txt");

            try
            {
                foreach (var profile in new[] { "PC", "Mobile" })
                {
                    var index = Array.IndexOf(QualitySettings.names, profile);
                    if (index < 0)
                        throw new InvalidOperationException($"Perfil gráfico ausente: {profile}.");

                    QualitySettings.SetQualityLevel(index, true);
                    past.SetActive(false);
                    present.SetActive(true);
                    Capture(present, profile, folder, log, false);
                    present.SetActive(false);
                    past.SetActive(true);
                    Capture(past, profile, folder, log, true);
                }
                File.AppendAllText(log, "CABINE_RENDER_OK" + Environment.NewLine);
                Debug.Log($"CABINE_RENDER_OK · Capturas em {folder}");
            }
            finally
            {
                QualitySettings.SetQualityLevel(previousQuality, true);
                present.SetActive(presentWasActive);
                past.SetActive(pastWasActive);
            }
        }

        private static void Capture(GameObject era, string profile, string folder, string log, bool monochrome)
        {
            var target = RenderTexture.GetTemporary(Width, Height, 24, RenderTextureFormat.ARGB32);
            var previousTarget = RenderTexture.active;
            var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            try
            {
                var camera = era.GetComponentInChildren<Camera>();
                var request = new UniversalRenderPipeline.SingleCameraRequest { destination = target };
                if (!RenderPipeline.SupportsRenderRequest(camera, request))
                    throw new InvalidOperationException($"O pipeline de {profile} não aceitou a captura.");
                // O primeiro quadro após trocar de perfil pode usar iluminação ainda não inicializada.
                for (var frame = 0; frame < 3; frame++)
                    RenderPipeline.SubmitRenderRequest(camera, request);
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                image.Apply(false);

                var pixels = image.GetPixels32();
                var chromatic = 0;
                var darkest = 255;
                var lightest = 0;
                foreach (var pixel in pixels)
                {
                    var min = Math.Min(pixel.r, Math.Min(pixel.g, pixel.b));
                    var max = Math.Max(pixel.r, Math.Max(pixel.g, pixel.b));
                    if (max - min > 8)
                        chromatic++;
                    var brightness = (pixel.r * 299 + pixel.g * 587 + pixel.b * 114) / 1000;
                    darkest = Math.Min(darkest, brightness);
                    lightest = Math.Max(lightest, brightness);
                }

                var filename = $"{profile}-{era.name}.png";
                File.WriteAllBytes(Path.Combine(folder, filename), image.EncodeToPNG());
                var colorShare = (float)chromatic / pixels.Length;
                var pipeline = GraphicsSettings.currentRenderPipeline;
                File.AppendAllText(log, FormattableString.Invariant(
                    $"{filename} · {pipeline?.name} · tons {darkest}–{lightest} · pixels coloridos {colorShare:P1}{Environment.NewLine}"));
                if (lightest - darkest < 60 || (monochrome ? colorShare > 0.01f : colorShare < 0.15f))
                    throw new InvalidOperationException($"Contraste ou paleta inesperados em {filename}. Consulte a captura.");
            }
            finally
            {
                RenderTexture.active = previousTarget;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.DestroyImmediate(image);
            }
        }
    }
}
