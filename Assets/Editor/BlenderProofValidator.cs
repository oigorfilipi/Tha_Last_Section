using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TheLastSection.Editor
{
    internal static class BlenderProofValidator
    {
        private const string ModelPath =
            "Assets/Prototipos/Verificacoes/BlenderUnity/AlavancaDeProva.fbx";

        [MenuItem("Tools/The Last Section/Validar prova Blender")]
        private static void Validate()
        {
            var logPath = Path.GetFullPath(Path.Combine(Application.dataPath,
                "../Logs/BlenderUnity-Prova.log"));
            Directory.CreateDirectory(Path.GetDirectoryName(logPath));
            try
            {
                var result = CheckModel();
                File.WriteAllText(logPath, result + Environment.NewLine);
                Debug.Log(result);
            }
            catch (InvalidOperationException exception)
            {
                var failure = "Falha na prova Blender Unity. " + exception.Message;
                File.WriteAllText(logPath, failure + Environment.NewLine);
                Debug.LogError(failure);
            }
        }

        private static string CheckModel()
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            Require(model != null, "Gere a alavanca no Blender e aguarde a importação do FBX.");

            var clips = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<AnimationClip>()
                .Where(clip => !clip.name.StartsWith("__preview__", StringComparison.Ordinal))
                .ToArray();
            Require(clips.Length == 1, "O FBX precisa importar um clip.");
            var action = clips[0];
            Require(Mathf.Abs(action.length - 1f) <= 0.08f, "A duração do clip difere de um segundo.");

            var preview = EditorSceneManager.NewPreviewScene();
            try
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(model, preview);
                var parts = instance.GetComponentsInChildren<Transform>(true);
                var piece = parts.SingleOrDefault(part => part.name == "Base");
                var pivot = parts.SingleOrDefault(part => part.name == "Eixo");
                var grip = parts.SingleOrDefault(part => part.name == "Pegador");
                Require(piece != null && pivot != null && grip != null && grip.IsChildOf(pivot),
                    "Confira a hierarquia Base, Eixo e Pegador.");

                var baseMesh = piece.GetComponent<MeshRenderer>();
                Require(baseMesh != null, "O FBX não tem a malha Base.");
                var size = baseMesh.bounds.size;
                Require(Mathf.Abs(size.x - 0.26f) <= 0.006f &&
                        Mathf.Abs(size.y - 0.03f) <= 0.006f &&
                        Mathf.Abs(size.z - 0.18f) <= 0.006f,
                    $"Base com dimensões inesperadas (X/Y/Z) {size:F3} m.");
                Require(Mathf.Abs(pivot.position.y - baseMesh.bounds.min.y - 0.065f) <= 0.006f,
                    "O pivô precisa ficar a 6,5 cm acima do plano de montagem.");

                var materials = instance.GetComponentsInChildren<MeshRenderer>(true)
                    .SelectMany(renderer => renderer.sharedMaterials)
                    .Where(material => material != null)
                    .Select(material => material.name)
                    .Distinct()
                    .ToArray();
                Require(materials.Length >= 3, "Confira a importação dos três materiais da prova.");

                action.SampleAnimation(instance, 0f);
                var start = pivot.rotation;
                var position = pivot.position;
                var startGrip = grip.position;
                action.SampleAnimation(instance, action.length / 2f);
                var travel = Quaternion.Angle(start, pivot.rotation);
                Require(travel >= 60f && travel <= 80f &&
                        Vector3.Distance(startGrip, grip.position) >= 0.08f &&
                        Vector3.Distance(position, pivot.position) <= 0.002f,
                    $"A animação movimentou {travel:F1} graus. Confira a rotação de 70° em torno do pivô fixo.");
                action.SampleAnimation(instance, action.length);
                Require(Quaternion.Angle(start, pivot.rotation) <= 5f, "A alavanca não retornou à pose inicial.");

                return $"PROVA_BLENDER_OK. Base {size:F3} m. Clip {action.length:F2} s. " +
                       $"Rotação {travel:F1}°. Materiais {materials.Length}.";
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(preview);
            }
        }

        private static void Require(bool valid, string message)
        {
            if (!valid)
                throw new InvalidOperationException(message);
        }
    }
}
