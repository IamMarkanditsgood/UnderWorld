using System.Collections;
using NUnit.Framework;
using UnderWorld.Gameplay.Characters;
using UnderWorld.Gameplay.Characters.Player;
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
    }
}
