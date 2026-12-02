using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastSection.EditorTools
{
    internal static class MontarCabinePiloto
    {
        private const string ScenePath = "Assets/Scenes/Prototipos/Comparação da Cabine/Comparação da Cabine.unity";
        private const string Menu = "The Last Section/Cabine piloto/";
        private const string ShaderName = "The Last Section/Cinema Toon";

        [MenuItem(Menu + "Abrir comparação", true)]
        private static bool CanOpen() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem(Menu + "Abrir comparação")]
        private static void Open()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    return;
                scene = EditorSceneManager.OpenScene(ScenePath);
            }

            var (present, past) = GetEras(scene);
            var meshCount = CheckEra(present) + CheckEra(past);
            var result = $"CABINE_UNITY_OK {meshCount} renderizadores das duas épocas · {ShaderName}";
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/CabinePiloto.log", result + Environment.NewLine);
            Debug.Log(result);
        }

        [MenuItem(Menu + "Ver Presente", true)]
        [MenuItem(Menu + "Ver Passado", true)]
        [MenuItem(Menu + "Testar renderização", true)]
        private static bool CanSwitch() => CanOpen() && SceneManager.GetActiveScene().path == ScenePath;

        [MenuItem(Menu + "Testar renderização")]
        private static void TestRendering()
        {
            var (present, past) = GetEras(SceneManager.GetActiveScene());
            CabinePilotoRenderTest.Run(present, past);
        }

        [MenuItem(Menu + "Ver Presente")]
        private static void ShowPresent() => ShowEra(true);

        [MenuItem(Menu + "Ver Passado")]
        private static void ShowPast() => ShowEra(false);

        private static void ShowEra(bool showPresent)
        {
            var scene = SceneManager.GetActiveScene();
            var (present, past) = GetEras(scene);
            Undo.RecordObjects(new UnityEngine.Object[] { present, past }, "Trocar época da Cabine piloto");
            present.SetActive(showPresent);
            past.SetActive(!showPresent);
            EditorSceneManager.MarkSceneDirty(scene);
        }

        private static (GameObject present, GameObject past) GetEras(Scene scene)
        {
            var roots = scene.GetRootGameObjects();
            return (roots.Single(root => root.name == "Presente"), roots.Single(root => root.name == "Passado"));
        }

        private static int CheckEra(GameObject era)
        {
            var renderers = era.GetComponentsInChildren<MeshRenderer>(true);
            if (renderers.Length == 0 || era.GetComponentsInChildren<Camera>(true).Length != 1)
                throw new InvalidOperationException($"Geometria ou câmera ausente em {era.name}.");

            foreach (var renderer in renderers)
            {
                var filter = renderer.GetComponent<MeshFilter>();
                if (filter == null || filter.sharedMesh == null)
                    throw new InvalidOperationException($"Malha ausente em {era.name}/{renderer.name}.");
                var materials = renderer.sharedMaterials;
                if (materials.Length != filter.sharedMesh.subMeshCount ||
                    materials.Any(material => material == null || material.shader == null || material.shader.name != ShaderName))
                    throw new InvalidOperationException($"Material Toon ausente em {era.name}/{renderer.name}.");
            }
            return renderers.Length;
        }
    }
}
