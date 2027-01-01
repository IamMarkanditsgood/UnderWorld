using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnderWorld.Gameplay.Characters;
using UnityEngine;
using UnityEngine.TestTools;

namespace UnderWorld.Tests.Characters
{
    public sealed class CharacterMotorTests
    {
        private const int ObstacleLayer = 0;
        private const int CharacterLayer = 6;
        private const float Step = 0.02f;

        private GameObject _world;
        private CharacterMotor _motor;

        [SetUp]
        public void SetUp()
        {
            _world = new GameObject("Test World");
            AddBox(new Vector3(0f, -0.5f, 0f), new Vector3(40f, 1f, 40f), ObstacleLayer);

            var character = new GameObject("Character") { layer = CharacterLayer };
            character.transform.SetParent(_world.transform);
            character.transform.position = new Vector3(0f, 0.05f, 0f);
            character.SetActive(false);

            var controller = character.AddComponent<CharacterController>();
            controller.center = Vector3.up;
            controller.height = 2f;
            controller.radius = 0.4f;
            controller.skinWidth = 0.04f;

            _motor = character.AddComponent<CharacterMotor>();
            SetField("_config", ScriptableObject.CreateInstance<MovementConfig>());
            SetField("_obstacleMask", (LayerMask)(1 << ObstacleLayer));
            SetField("_characterMask", (LayerMask)(1 << CharacterLayer));
            character.SetActive(true);
            Physics.SyncTransforms();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_world);

        [UnityTest]
        public IEnumerator Move_ForOneSecond_CoversAboutTheSpeed()
        {
            for (int i = 0; i < 50; i++)
            {
                _motor.Move(Vector3.forward);
                _motor.Tick(Step, 5f);
            }

            yield return null;
            Assert.That(_motor.transform.position.z, Is.EqualTo(5f).Within(0.5f));
            Assert.That(_motor.IsGrounded, Is.True);
        }

        [UnityTest]
        public IEnumerator TryTeleport_InTheOpen_CoversFullDistance()
        {
            Assert.That(_motor.TryTeleport(Vector3.forward * 5f), Is.True);
            yield return null;
            Assert.That(_motor.transform.position.z, Is.EqualTo(5f).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator TryTeleport_TowardsWall_StopsBeforeIt()
        {
            AddBox(new Vector3(0f, 1f, 3f), new Vector3(4f, 2f, 1f), ObstacleLayer);
            Physics.SyncTransforms();

            Assert.That(_motor.TryTeleport(Vector3.forward * 5f), Is.True);
            yield return null;
            Assert.That(_motor.transform.position.z, Is.InRange(1.5f, 2.15f));
        }

        [UnityTest]
        public IEnumerator TryTeleport_ThroughCharacter_LandsBehindIt()
        {
            AddBox(new Vector3(0f, 1f, 2f), new Vector3(1f, 2f, 1f), CharacterLayer);
            Physics.SyncTransforms();

            Assert.That(_motor.TryTeleport(Vector3.forward * 5f), Is.True);
            yield return null;
            Assert.That(_motor.transform.position.z, Is.EqualTo(5f).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator TryTeleport_IntoCharacter_StopsInFreeSpot()
        {
            AddBox(new Vector3(0f, 1f, 5f), new Vector3(1f, 2f, 1f), CharacterLayer);
            Physics.SyncTransforms();

            Assert.That(_motor.TryTeleport(Vector3.forward * 5f), Is.True);
            yield return null;
            Assert.That(_motor.transform.position.z, Is.InRange(3.5f, 4.15f));
        }

        private void AddBox(Vector3 position, Vector3 size, int layer)
        {
            var box = new GameObject("Box") { layer = layer };
            box.transform.SetParent(_world.transform);
            box.transform.position = position;
            box.AddComponent<BoxCollider>().size = size;
        }

        // Test doubles for values that are normally assigned in the prefab.
        private void SetField(string field, object value) =>
            typeof(CharacterMotor).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(_motor, value);
    }
}
