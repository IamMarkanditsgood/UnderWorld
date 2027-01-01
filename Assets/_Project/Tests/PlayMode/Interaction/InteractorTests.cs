using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnderWorld.Core.Combat;
using UnderWorld.Gameplay.Combat;
using UnderWorld.Gameplay.Interaction;
using UnderWorld.Gameplay.World;
using UnityEngine;
using UnityEngine.TestTools;

namespace UnderWorld.Tests.Interaction
{
    public sealed class InteractorTests
    {
        private GameObject _world;
        private Combatant _combatant;
        private Interactor _interactor;

        [SetUp]
        public void SetUp()
        {
            _world = new GameObject("Test World");
            var user = new GameObject("User");
            user.transform.SetParent(_world.transform);
            _interactor = user.AddComponent<Interactor>();
            _combatant = new Combatant(Team.Player, 100f);
            user.GetComponent<CombatantBody>().Initialize(_combatant);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_world);

        [Test]
        public void TryInteract_WithinReach_OpensDoorAndReportsIt()
        {
            Door door = AddDoor(new Vector3(0f, 1f, 2f));
            var events = new List<InteractionEvent>();
            door.Happened += events.Add;

            Assert.That(_interactor.TryInteract(door), Is.True);

            Assert.That(door.IsOpen, Is.True);
            Assert.That(events, Has.Count.EqualTo(2));
            Assert.That(events[0].Kind, Is.EqualTo(InteractionEventKind.Activated));
            Assert.That(events[1].Kind, Is.EqualTo(InteractionEventKind.Used));
            Assert.That(events[1].User, Is.EqualTo(_interactor.gameObject));
        }

        [Test]
        public void TryInteract_Twice_ClosesDoor()
        {
            Door door = AddDoor(new Vector3(0f, 1f, 2f));
            _interactor.TryInteract(door);
            _interactor.TryInteract(door);
            Assert.That(door.IsOpen, Is.False);
        }

        [Test]
        public void TryInteract_TooFar_DoesNothing()
        {
            Door door = AddDoor(new Vector3(0f, 1f, 4f));
            Assert.That(_interactor.TryInteract(door), Is.False);
            Assert.That(door.IsOpen, Is.False);
        }

        [Test]
        public void TryInteract_BehindWall_DoesNothing()
        {
            Door door = AddDoor(new Vector3(0f, 1f, 2f));
            AddBox("Wall", new Vector3(0f, 1f, 1f), new Vector3(3f, 2f, 0.2f));
            Physics.SyncTransforms();
            Assert.That(_interactor.TryInteract(door), Is.False);
        }

        [Test]
        public void TryInteract_WhenDead_DoesNothing()
        {
            Door door = AddDoor(new Vector3(0f, 1f, 2f));
            _combatant.TakeDamage(new Damage(1000f));
            Assert.That(_interactor.TryInteract(door), Is.False);
        }

        [Test]
        public void TryInteract_DestroyedTarget_ReturnsFalse()
        {
            Door door = AddDoor(new Vector3(0f, 1f, 2f));
            Object.DestroyImmediate(door.gameObject);
            Assert.That(_interactor.TryInteract(door), Is.False);
        }

        [Test]
        public void Door_NotOpenedByHand_StillObeysCommands()
        {
            Door door = AddDoor(new Vector3(0f, 1f, 2f));
            SetField(door, "_opensByHand", false);

            Assert.That(_interactor.TryInteract(door), Is.False);
            door.Open();
            Assert.That(door.IsOpen, Is.True);
        }

        [UnityTest]
        public IEnumerator Focus_PicksObjectNearestToCursor()
        {
            Door left = AddDoor(new Vector3(-1.5f, 1f, 0f));
            Door right = AddDoor(new Vector3(1.5f, 1f, 0f));
            var focus = _interactor.gameObject.AddComponent<InteractionFocus>();
            yield return null;

            focus.Refresh(Vector3.left * 5f);
            Assert.That(focus.Current, Is.SameAs(left));
            focus.Refresh(Vector3.right * 5f);
            Assert.That(focus.Current, Is.SameAs(right));

            _interactor.transform.position = Vector3.forward * 20f;
            Assert.That(focus.Current, Is.Null);
        }

        private Door AddDoor(Vector3 position)
        {
            Door door = AddBox("Door", position, Vector3.one).AddComponent<Door>();
            Physics.SyncTransforms();
            return door;
        }

        private GameObject AddBox(string name, Vector3 position, Vector3 size)
        {
            var box = new GameObject(name);
            box.transform.SetParent(_world.transform);
            box.transform.position = position;
            box.AddComponent<BoxCollider>().size = size;
            return box;
        }

        private static void SetField(Component target, string field, object value) =>
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
    }
}
