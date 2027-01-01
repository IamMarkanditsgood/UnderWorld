using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnderWorld.Core.Combat;
using UnderWorld.Gameplay.Characters;
using UnityEngine;
using UnityEngine.TestTools;

namespace UnderWorld.Tests.Characters
{
    public sealed class CharacterFacingTests
    {
        private const float MoveSpeed = 5f;
        private const float TurnSeconds = 0.5f;

        private Character _character;

        [SetUp]
        public void SetUp()
        {
            var body = new GameObject("Character");
            body.SetActive(false);
            body.AddComponent<WalkRightLookBack>();
            _character = body.AddComponent<Character>();
            SetField(body.GetComponent<CharacterMotor>(), "_config", ScriptableObject.CreateInstance<MovementConfig>());
            SetField(body.GetComponent<CharacterSockets>(), "_projectileOrigin", body.transform);
            SetField(body.GetComponent<CharacterSockets>(), "_weapon", body.transform);
            // Same as in the prefab: at a high frame rate the default drops the tiny steps.
            body.GetComponent<CharacterController>().minMoveDistance = 0f;
            body.SetActive(true);

            var combatant = new Combatant(Team.Player, 100f);
            combatant.Stats.SetBase(StatType.MoveSpeed, MoveSpeed);
            _character.Initialize(combatant);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_character.gameObject);

        [UnityTest]
        public IEnumerator Walking_KeepsFacingTheAimPoint()
        {
            yield return new WaitForSeconds(TurnSeconds);

            Assert.That(_character.transform.position.x, Is.GreaterThan(1f));
            Assert.That(Vector3.Angle(_character.transform.forward, Vector3.back), Is.LessThan(1f));
        }

        private static void SetField(Component target, string field, object value) =>
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);

        private sealed class WalkRightLookBack : MonoBehaviour, ICharacterBrain
        {
            public void Think(Character character, float deltaTime)
            {
                character.Move(Vector3.right);
                character.LookAt(character.transform.position + Vector3.back * 3f);
            }
        }
    }
}
