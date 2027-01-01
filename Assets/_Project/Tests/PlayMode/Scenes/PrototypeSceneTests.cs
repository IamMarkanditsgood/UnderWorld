using System.Collections;
using NUnit.Framework;
using UnderWorld.Gameplay.Characters;
using UnderWorld.Gameplay.Characters.Player;
using UnderWorld.Gameplay.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UnderWorld.Tests.Scenes
{
    /// <summary>Loads the real scene, so a broken reference in a prefab or config fails here.</summary>
    public sealed class PrototypeSceneTests
    {
        private const string SceneName = "Prototype";
        private const float CameraCatchUpSeconds = 1.5f;
        private const float GateSeconds = 0.6f;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync(SceneName);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Start_SpawnsPlayerAndDummies()
        {
            Assert.That(Object.FindObjectsByType<PlayerBrain>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(
                Object.FindObjectsByType<Character>(FindObjectsSortMode.None), Has.Length.GreaterThan(1));
            yield return null;
        }

        [UnityTest]
        public IEnumerator Camera_FollowsPlayer()
        {
            var player = Object.FindFirstObjectByType<PlayerBrain>().GetComponent<Character>();
            Transform camera = Object.FindFirstObjectByType<PlayerCamera>().transform;
            yield return new WaitForSeconds(CameraCatchUpSeconds);
            Vector3 offset = camera.position - player.transform.position;
            Vector3 start = player.transform.position;

            Assert.That(player.Motor.TryTeleport(Vector3.back * 2f), Is.True);
            yield return new WaitForSeconds(CameraCatchUpSeconds);

            Assert.That(Vector3.Distance(start, player.transform.position), Is.GreaterThan(1f));
            Vector3 drift = camera.position - player.transform.position - offset;
            Assert.That(drift.magnitude, Is.LessThan(0.1f));
        }

        [UnityTest]
        public IEnumerator Lever_OpensAndClosesGate()
        {
            var lever = Object.FindFirstObjectByType<Lever>();
            Door gate = GameObject.Find("Gate").GetComponent<Door>();
            Transform leaf = gate.GetComponentInChildren<TwoPoseMotion>().transform;
            Vector3 closed = leaf.position;

            Assert.That(gate.CanInteract(null), Is.False);
            lever.Interact(null);
            Assert.That(gate.IsOpen, Is.True);
            yield return new WaitForSeconds(GateSeconds);
            Assert.That(Vector3.Distance(closed, leaf.position), Is.GreaterThan(1.5f));

            lever.Interact(null);
            yield return new WaitForSeconds(GateSeconds);
            Assert.That(gate.IsOpen, Is.False);
            Assert.That(Vector3.Distance(closed, leaf.position), Is.LessThan(0.01f));
        }

        [UnityTest]
        public IEnumerator Player_NextToDoor_CanOpenIt()
        {
            var player = Object.FindFirstObjectByType<PlayerBrain>().GetComponent<Character>();
            Door door = GameObject.Find("Door").GetComponent<Door>();
            Assert.That(player.Interactor.TryInteract(door), Is.False, "Too far from the spawn point.");

            Vector3 toDoor = door.transform.position + Vector3.forward * 1.5f - player.transform.position;
            Assert.That(player.Motor.TryTeleport(toDoor), Is.True);
            Physics.SyncTransforms();

            Assert.That(player.Interactor.TryInteract(door), Is.True);
            Assert.That(door.IsOpen, Is.True);
            yield return null;
        }
    }
}
