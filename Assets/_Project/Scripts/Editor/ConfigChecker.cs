using System.Collections.Generic;
using System.Linq;
using UnderWorld.Core.Combat;
using UnderWorld.Gameplay.Abilities;
using UnderWorld.Gameplay.Characters;
using UnderWorld.Gameplay.Weapons;
using UnityEditor;
using UnityEngine;

namespace UnderWorld.Editor
{
    /// <summary>Finds mistakes in configs before the game runs. Designers read the messages, so they are plain.</summary>
    public static class ConfigChecker
    {
        [MenuItem("UnderWorld/Check Configs")]
        private static void CheckFromMenu()
        {
            int count = 0;
            foreach (ScriptableObject config in FindConfigs())
            {
                foreach (string problem in FindProblems(config))
                {
                    Debug.LogWarning($"{config.name}: {problem}", config);
                    count++;
                }
            }

            string summary = count == 0
                ? "No mistakes found."
                : $"Mistakes found: {count}. They are in the Console, click a line to see its asset.";
            EditorUtility.DisplayDialog("Check Configs", summary, "OK");
        }

        public static IEnumerable<ScriptableObject> FindConfigs()
        {
            return FindAll<AbilityDefinition>().Cast<ScriptableObject>()
                .Concat(FindAll<ComboDefinition>())
                .Concat(FindAll<StatusDefinition>())
                .Concat(FindAll<WeaponDefinition>())
                .Concat(FindAll<CharacterDefinition>());
        }

        public static IEnumerable<string> FindProblems(Object config)
        {
            return config switch
            {
                AbilityDefinition ability => CheckAbility(ability),
                ComboDefinition combo => CheckCombo(combo),
                StatusDefinition status => CheckStatus(status),
                WeaponDefinition weapon => CheckWeapon(weapon),
                CharacterDefinition character => CheckCharacter(character),
                _ => Enumerable.Empty<string>()
            };
        }

        private static IEnumerable<string> CheckAbility(AbilityDefinition ability)
        {
            if (ability.Delivery == null) yield return "Delivery is not set: choose how the ability reaches its target.";
            if (ability.Effects.Count == 0) yield return "Effects is empty, so the ability does nothing.";
            if (ability.Effects.Contains(null)) yield return "Effects has an empty row: choose its type or delete it.";
            if (ability.Targets == TargetFilter.Nobody) yield return "Targets is set to nobody.";

            foreach (string field in FindEmptyPartReferences(ability)) yield return $"the field {field} is empty.";

            ResourceCost cost = ability.CreateSpec().Cost;
            if (cost.Amount > 0f && !FindAll<CharacterDefinition>().Any(character => CanEverPay(character, cost)))
            {
                yield return $"it costs {cost.Amount} {cost.Type}, but no character has that much.";
            }
        }

        private static IEnumerable<string> CheckCombo(ComboDefinition combo)
        {
            if (combo.Steps.Count == 0) yield return "Steps is empty.";

            for (int i = 0; i < combo.Steps.Count; i++)
            {
                ComboDefinition.Step step = combo.Steps[i];
                if (step.After == null || step.Request == null || step.Next == null)
                {
                    yield return $"step {i} needs all of After, Request and Next.";
                }
            }
        }

        private static IEnumerable<string> CheckStatus(StatusDefinition status)
        {
            StatusSpec spec = status.Spec;
            if (spec.TickInterval <= 0f && (spec.DamagePerTick > 0f || spec.HealPerTick > 0f))
            {
                yield return "Damage Per Tick and Heal Per Tick do nothing while Tick Interval is 0.";
            }

            if (FindAll<StatusDefinition>().Any(other => other != status && other.name == status.name))
            {
                yield return "another status has the same name, and the game will confuse them.";
            }
        }

        private static IEnumerable<string> CheckWeapon(WeaponDefinition weapon)
        {
            if (weapon.Attack == null) yield return "Attack is not set, so the weapon cannot attack.";
            if (weapon.Abilities.Contains(null)) yield return "Abilities has an empty row.";
            if (weapon.Combos.Contains(null)) yield return "Combos has an empty row.";
            if (weapon.HeldPrefab == null) yield return "Held Prefab is not set, so the weapon is invisible in the hand.";

            if (weapon.PickupPrefab == null)
            {
                yield return "Pickup Prefab is not set, so a dropped weapon disappears.";
            }
            else if (weapon.PickupPrefab.Weapon != weapon)
            {
                yield return $"the prefab {weapon.PickupPrefab.name} gives another weapon: choose this one in its Weapon field.";
            }

            if (weapon.Attack == null) yield break;

            foreach (ComboDefinition combo in weapon.Combos)
            {
                if (combo != null && combo.Steps.All(step => step.After != weapon.Attack))
                {
                    yield return $"the combo {combo.name} does not start from Attack, so it never begins.";
                }
            }
        }

        private static IEnumerable<string> CheckCharacter(CharacterDefinition character)
        {
            if (character.Prefab == null) yield return "Prefab is not set.";
            if (character.StartingAbilities.Contains(null)) yield return "Starting Abilities has an empty row.";
            if (character.StartingCombos.Contains(null)) yield return "Starting Combos has an empty row.";
        }

        private static bool CanEverPay(CharacterDefinition character, ResourceCost cost) =>
            character.Combat.Create().Resources.GetMax(cost.Type) >= cost.Amount;

        // Looks through the serialized data, so new deliveries and effects are checked without changes here.
        private static IEnumerable<string> FindEmptyPartReferences(AbilityDefinition ability)
        {
            using var serialized = new SerializedObject(ability);
            foreach (string part in new[] { "_delivery", "_effects" })
            {
                SerializedProperty property = serialized.FindProperty(part);
                SerializedProperty end = property.GetEndProperty();
                while (property.Next(true) && !SerializedProperty.EqualContents(property, end))
                {
                    if (property.propertyType != SerializedPropertyType.ObjectReference) continue;
                    if (property.objectReferenceValue == null) yield return property.displayName;
                }
            }
        }

        private static IEnumerable<T> FindAll<T>() where T : ScriptableObject
        {
            return AssetDatabase.FindAssets($"t:{typeof(T).Name}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<T>)
                .Where(config => config != null);
        }
    }
}
