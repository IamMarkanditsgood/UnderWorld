using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnderWorld.Core.Abilities;
using UnderWorld.Core.Combat;
using UnderWorld.Gameplay.Abilities;
using UnderWorld.Gameplay.Combat;
using UnderWorld.Gameplay.Weapons;
using UnityEngine;

namespace UnderWorld.Tests.Weapons
{
    public sealed class CharacterEquipmentTests
    {
        private GameObject _owner;
        private CharacterAbilities _abilities;
        private CharacterEquipment _equipment;
        private AbilityDefinition _own;
        private AbilityDefinition _attack;
        private WeaponDefinition _weapon;

        [SetUp]
        public void SetUp()
        {
            _owner = new GameObject("Owner");
            var body = _owner.AddComponent<CombatantBody>();
            body.Initialize(new Combatant(Team.Player, 100f));
            _abilities = _owner.AddComponent<CharacterAbilities>();
            _abilities.Initialize(body, _owner.transform);
            _equipment = _owner.AddComponent<CharacterEquipment>();
            _equipment.Initialize(_abilities, _owner.transform);

            _own = CreateAbility();
            _attack = CreateAbility();
            _weapon = ScriptableObject.CreateInstance<WeaponDefinition>();
            SetField(_weapon, "_attack", _attack);
            SetField(_weapon, "_abilities", new[] { _own });
            _abilities.Grant(_own);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_owner);
            Object.DestroyImmediate(_weapon);
            Object.DestroyImmediate(_own);
            Object.DestroyImmediate(_attack);
        }

        [Test]
        public void Attack_WorksOnlyWhileTheWeaponIsHeld()
        {
            Assert.That(Use(_attack), Is.EqualTo(ActivationResult.NotGranted));

            _equipment.Equip(_weapon);
            Assert.That(Use(_attack), Is.EqualTo(ActivationResult.Success));

            _equipment.Drop();
            Assert.That(Use(_attack), Is.EqualTo(ActivationResult.NotGranted));
        }

        [Test]
        public void Drop_KeepsAbilityTheCharacterHadBefore()
        {
            _equipment.Equip(_weapon);
            _equipment.Drop();

            Assert.That(Use(_own), Is.EqualTo(ActivationResult.Success));
        }

        private ActivationResult Use(AbilityDefinition ability) => _abilities.TryActivate(ability, Vector3.forward);

        private static AbilityDefinition CreateAbility()
        {
            var ability = ScriptableObject.CreateInstance<AbilityDefinition>();
            SetField(ability, "_delivery", new SelfDelivery());
            SetField(ability, "_effects", new List<AbilityEffect>());
            return ability;
        }

        private static void SetField(Object target, string field, object value) =>
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
    }
}
