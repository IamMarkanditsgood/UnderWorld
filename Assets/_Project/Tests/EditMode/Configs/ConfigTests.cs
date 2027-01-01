using System.Linq;
using NUnit.Framework;
using UnderWorld.Editor;
using UnderWorld.Gameplay.Abilities;
using UnderWorld.Gameplay.Weapons;
using UnityEditor;
using UnityEngine;

namespace UnderWorld.Tests.Configs
{
    public sealed class ConfigTests
    {
        private const string TestName = "CopierTestWeapon";

        [TearDown]
        public void DeleteCopies()
        {
            foreach (string guid in AssetDatabase.FindAssets(TestName))
            {
                AssetDatabase.DeleteAsset(AssetDatabase.GUIDToAssetPath(guid));
            }
        }

        [Test]
        public void ProjectConfigs_HaveNoProblems()
        {
            var problems = ConfigChecker.FindConfigs()
                .SelectMany(config => ConfigChecker.FindProblems(config).Select(problem => $"{config.name}: {problem}"));

            Assert.That(problems, Is.Empty);
        }

        [Test]
        public void EmptyAbility_IsReported()
        {
            var ability = ScriptableObject.CreateInstance<AbilityDefinition>();

            Assert.That(ConfigChecker.FindProblems(ability), Is.Not.Empty);
            Object.DestroyImmediate(ability);
        }

        [Test]
        public void CopiedWeapon_IsCompleteAndSeparateFromTheOriginal()
        {
            WeaponDefinition sword = AssetDatabase.LoadAssetAtPath<WeaponDefinition>(
                "Assets/_Project/Configs/Weapons/Sword.asset");

            WeaponDefinition copy = WeaponCopier.Copy(sword, TestName, "Test");

            Assert.That(copy.name, Is.EqualTo(TestName));
            Assert.That(copy.DisplayName, Is.EqualTo("Test"));
            Assert.That(ConfigChecker.FindProblems(copy), Is.Empty);
            Assert.That(copy.Attack, Is.Not.SameAs(sword.Attack));
            Assert.That(copy.Attack.ActiveVisual, Is.Not.SameAs(sword.Attack.ActiveVisual));
            Assert.That(copy.HeldPrefab, Is.Not.SameAs(sword.HeldPrefab));
            Assert.That(copy.Combos[0].Steps[1].Request, Is.SameAs(copy.Attack));
            Assert.That(sword.PickupPrefab.Weapon, Is.SameAs(sword));
        }
    }
}
