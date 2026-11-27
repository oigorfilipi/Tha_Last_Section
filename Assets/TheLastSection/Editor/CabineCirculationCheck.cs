using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheLastSection.EditorTools
{
    internal static class CabineCirculationCheck
    {
        private const string ScenePath = "Assets/TheLastSection/Scenes/CinemaPrototipo.unity";
        private const string MenuPath = "The Last Section/Cabine jogável/Validar circulação";
        private const string LogPath = "Logs/CirculacaoCabine.log";
        private const float Step = 0.05f;
        private const float Tolerance = 0.005f;

        [MenuItem(MenuPath, true)]
        private static bool CanRun() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem(MenuPath)]
        private static void Run()
        {
            Directory.CreateDirectory("Logs");
            var scene = default(Scene);
            try
            {
                scene = EditorSceneManager.OpenPreviewScene(ScenePath);
                var result = Check(scene);
                File.WriteAllText(LogPath, result + Environment.NewLine);
                Debug.Log(result);
            }
            catch (Exception exception)
            {
                File.WriteAllText(LogPath, $"CABINE_CIRCULACAO_FALHOU · {exception.Message}\n{exception.StackTrace}");
                Debug.LogException(exception);
            }
            finally
            {
                if (scene.IsValid())
                    EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        private static string Check(Scene scene)
        {
            var roots = scene.GetRootGameObjects();
            T Find<T>() where T : Component => roots.SelectMany(root => root.GetComponentsInChildren<T>(true)).Single();

            var player = Find<CharacterController>();
            var projector = Find<CinemaProjector>();
            var door = ReadReference<Animator>(Find<TechnicalDoor>(), "animator");
            var plate = Find<CartPressurePlate>();
            var gate = ReadReference<Animator>(plate, "gateAnimator");
            var cart = ReadReference<Transform>(plate, "cart").GetComponent<Rigidbody>();
            var cartBox = cart.GetComponentsInChildren<BoxCollider>().Single(box => !box.isTrigger);
            var pressure = plate.GetComponent<BoxCollider>();
            var key = Find<KeyPickup>().GetComponent<BoxCollider>();
            var fragments = roots.SelectMany(root => root.GetComponentsInChildren<FilmFragment>(true)).ToArray();
            var panel = Find<ProjectionPanel>();
            var compartment = Find<CompartmentRelease>();
            var exit = Find<ExitZone>().GetComponent<BoxCollider>();
            var present = ReadReference<GameObject>(projector, "presentSet");
            var past = ReadReference<GameObject>(projector, "pastSet");
            var solids = roots.SelectMany(root => root.GetComponentsInChildren<Collider>(true))
                .Where(collider => !collider.isTrigger && !collider.transform.IsChildOf(player.transform))
                .ToArray();

            var probeObject = new GameObject("Cápsula de teste");
            SceneManager.MoveGameObjectToScene(probeObject, scene);
            probeObject.layer = player.gameObject.layer;
            probeObject.transform.localScale = player.transform.lossyScale;
            probeObject.transform.rotation = player.transform.rotation;
            var capsule = probeObject.AddComponent<CapsuleCollider>();
            capsule.center = player.center;
            capsule.height = player.height;
            capsule.radius = player.radius;
            var spawn = player.transform.position;
            Vector3 Point(float x, float z) => new Vector3(x, spawn.y, z);
            var hall = Point(0f, -6.4f);
            var projectorApproach = Point(projector.transform.position.x, hall.z);
            var westAisle = Point(-5.5f, -6.4f);
            var eastAisle = Point(5.5f, -6.4f);
            var doorPoint = Point(door.transform.position.x, door.transform.position.z);
            var gatePoint = Point(gate.transform.position.x, gate.transform.position.z);

            present.SetActive(true);
            past.SetActive(false);
            Trace("Chegada ao projetor no Presente", capsule, solids, spawn, hall, projectorApproach);
            Require(Blocker(capsule, Point(westAisle.x, doorPoint.z), solids) != null,
                "O acesso oeste precisa ficar bloqueado no Presente.");

            present.SetActive(false);
            past.SetActive(true);
            Trace("Chegada ao projetor no Passado", capsule, solids, spawn, hall, projectorApproach);
            Require(Blocker(capsule, doorPoint, solids) != null && Blocker(capsule, gatePoint, solids) != null,
                "O Passado precisa isolar a área de manobra do carrinho.");
            var keyPoint = Point(key.transform.position.x, key.transform.position.z);
            var boothFragment = fragments.Single(fragment => fragment.transform.IsChildOf(past.transform));
            var boothTrigger = boothFragment.GetComponent<BoxCollider>();
            var fragmentPoint = Point(boothTrigger.transform.position.x, boothTrigger.transform.position.z);
            Trace("Projetor e chave no Passado", capsule, solids,
                projectorApproach, westAisle, Point(westAisle.x, 5.45f),
                Point(-4.65f, 5.45f), Point(-4.65f, 6.65f), keyPoint, fragmentPoint);
            Require(OverlapsTrigger(capsule, keyPoint, key), "A cápsula precisa alcançar o gatilho da chave.");
            Require(OverlapsTrigger(capsule, fragmentPoint, boothTrigger), "A cápsula precisa alcançar o fragmento do Passado.");

            present.SetActive(true);
            past.SetActive(false);
            Require(Blocker(capsule, doorPoint, solids.Where(collider => collider.transform.IsChildOf(door.transform))) != null,
                "A porta técnica fechada precisa bloquear a passagem.");
            Require(Blocker(capsule, gatePoint, solids.Where(collider => collider.transform.IsChildOf(gate.transform))) != null,
                "A grade fechada precisa bloquear a passagem.");
            var behindCart = Point(cart.transform.position.x + 0.84f, cart.transform.position.z);
            SampleOpen(door, "AbrirPortaTecnica");
            Trace("Porta aberta e acesso atrás do carrinho", capsule, solids,
                projectorApproach, hall, eastAisle, Point(eastAisle.x, 5.5f), Point(behindCart.x, 6.5f), behindCart);

            var cartStart = cartBox.transform.position;
            var movement = pressure.transform.position - cart.transform.position;
            movement.y = 0f;
            var cartFinish = cartStart + movement;
            Trace("Deslocamento do carrinho", cartBox, solids.Where(collider => collider.attachedRigidbody != cart),
                cartStart, cartFinish);
            Require(OverlapsTrigger(cartBox, cartFinish, pressure), "O carrinho precisa alcançar o gatilho da placa.");

            cart.transform.position += movement;
            SampleOpen(gate, "AbrirGradeCabine");
            var panelApproach = Point(panel.transform.position.x, panel.transform.position.z + 1.15f);
            Trace("Grade aberta e acesso ao painel", capsule, solids, behindCart,
                Point(behindCart.x, 7.12f), Point(-1.2f, 7.12f), Point(-1.2f, panelApproach.z), panelApproach);

            var finalFragment = fragments.Single(fragment => fragment.transform.IsChildOf(compartment.transform));
            var finalTrigger = finalFragment.GetComponent<BoxCollider>();
            var compartmentFront = Point(compartment.transform.position.x, compartment.transform.position.z - 0.88f);
            var lid = compartment.GetComponent<Animator>();
            SampleOpen(lid, "AbrirCompartimento");
            finalFragment.transform.parent.gameObject.SetActive(true);
            Trace("Painel e compartimento aberto", capsule, solids, panelApproach, compartmentFront);
            Require(OverlapsTrigger(capsule, compartmentFront, finalTrigger), "A cápsula precisa alcançar o fragmento do compartimento.");

            var exitPoint = Point(exit.transform.position.x, exit.transform.position.z);
            Trace("Compartimento e rota de saída", capsule, solids, compartmentFront, Point(exitPoint.x, compartmentFront.z), exitPoint);
            Require(OverlapsTrigger(capsule, exitPoint, exit), "A cápsula precisa alcançar o gatilho da saída.");

            return $"CABINE_CIRCULACAO_OK · Duas épocas, porta, grade, carrinho, painel, fragmentos e saída. " +
                   $"Deslocamento do carrinho: {movement.magnitude:F2} m. Verificação geométrica no Editor.";
        }

        private static T ReadReference<T>(Component component, string propertyName) where T : UnityEngine.Object
        {
            using var data = new SerializedObject(component);
            var reference = data.FindProperty(propertyName)?.objectReferenceValue as T;
            if (reference == null)
                throw new InvalidOperationException($"Confira o campo {propertyName} em {component.name}.");
            return reference;
        }

        private static void SampleOpen(Animator animator, string clipName)
        {
            var clip = animator.runtimeAnimatorController.animationClips.Single(item => item.name == clipName);
            clip.SampleAnimation(animator.gameObject, clip.length);
        }

        private static void Trace(string section, Collider probe, IEnumerable<Collider> obstacles,
            params Vector3[] points)
        {
            var solids = obstacles.ToArray();
            for (var i = 1; i < points.Length; i++)
            {
                var start = points[i - 1];
                var end = points[i];
                var steps = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(start, end) / Step));
                for (var step = 0; step <= steps; step++)
                {
                    var position = Vector3.Lerp(start, end, step / (float)steps);
                    var blocker = Blocker(probe, position, solids);
                    if (blocker != null)
                        throw new InvalidOperationException($"{section} em {position:F2}. Colisor {blocker.name}.");
                }
            }
        }

        private static Collider Blocker(Collider probe, Vector3 position,
            IEnumerable<Collider> solids) =>
            solids.FirstOrDefault(other => CanCollide(probe, other) && Penetrates(probe, position, other));

        private static bool OverlapsTrigger(Collider probe, Vector3 position, Collider trigger) =>
            trigger.isTrigger && CanCollide(probe, trigger) && Penetrates(probe, position, trigger);

        private static bool CanCollide(Collider probe, Collider other) =>
            other.enabled && other.gameObject.activeInHierarchy &&
            !Physics.GetIgnoreLayerCollision(probe.gameObject.layer, other.gameObject.layer);

        private static bool Penetrates(Collider probe, Vector3 position, Collider other) =>
            Physics.ComputePenetration(probe, position, probe.transform.rotation,
                other, other.transform.position, other.transform.rotation, out _, out var depth) && depth > Tolerance;

        private static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}
