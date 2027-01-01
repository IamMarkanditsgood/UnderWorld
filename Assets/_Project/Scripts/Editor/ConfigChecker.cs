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
    /// <summary>
    /// Finds mistakes in configs before the game runs. Messages are in Ukrainian because designers read them.
    /// </summary>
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
                ? "Усе гаразд, помилок не знайдено."
                : $"Знайдено помилок: {count}. Вони в Console, клік по рядку покаже потрібний ассет.";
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
            if (ability.Delivery == null) yield return "не вибрано Delivery, тобто як здібність досягає цілі.";
            if (ability.Effects.Count == 0) yield return "немає жодного ефекту в Effects, здібність нічого не зробить.";
            if (ability.Effects.Contains(null)) yield return "в Effects є порожній рядок: вибери тип або видали його.";
            if (ability.Targets == TargetFilter.Nobody) yield return "у Targets нікого не вибрано.";

            foreach (string field in FindEmptyPartReferences(ability)) yield return $"порожнє поле {field}.";

            ResourceCost cost = ability.CreateSpec().Cost;
            if (cost.Amount > 0f && !FindAll<CharacterDefinition>().Any(character => CanEverPay(character, cost)))
            {
                yield return $"коштує {cost.Amount} {cost.Type}, але жоден персонаж стільки не має.";
            }
        }

        private static IEnumerable<string> CheckCombo(ComboDefinition combo)
        {
            if (combo.Steps.Count == 0) yield return "немає жодного кроку в Steps.";

            for (int i = 0; i < combo.Steps.Count; i++)
            {
                ComboDefinition.Step step = combo.Steps[i];
                if (step.After == null || step.Request == null || step.Next == null)
                {
                    yield return $"у кроці {i} заповнені не всі поля After, Request, Next.";
                }
            }
        }

        private static IEnumerable<string> CheckStatus(StatusDefinition status)
        {
            StatusSpec spec = status.Spec;
            if (spec.TickInterval <= 0f && (spec.DamagePerTick > 0f || spec.HealPerTick > 0f))
            {
                yield return "є Damage Per Tick або Heal Per Tick, але Tick Interval дорівнює 0, тому вони не діють.";
            }

            if (FindAll<StatusDefinition>().Any(other => other != status && other.name == status.name))
            {
                yield return "є інший статус із такою самою назвою, гра їх сплутає.";
            }
        }

        private static IEnumerable<string> CheckWeapon(WeaponDefinition weapon)
        {
            if (weapon.Attack == null) yield return "не вибрано Attack, зброя не зможе бити.";
            if (weapon.Abilities.Contains(null)) yield return "в Abilities є порожній рядок.";
            if (weapon.Combos.Contains(null)) yield return "у Combos є порожній рядок.";
            if (weapon.HeldPrefab == null) yield return "не вибрано Held Prefab, зброї не буде видно в руці.";

            if (weapon.PickupPrefab == null)
            {
                yield return "не вибрано Pickup Prefab, викинута зброя зникне.";
            }
            else if (weapon.PickupPrefab.Weapon != weapon)
            {
                yield return $"префаб {weapon.PickupPrefab.name} дає іншу зброю: вибери цю в його полі Weapon.";
            }

            if (weapon.Attack == null) yield break;

            foreach (ComboDefinition combo in weapon.Combos)
            {
                if (combo != null && combo.Steps.All(step => step.After != weapon.Attack))
                {
                    yield return $"комбо {combo.name} не починається з Attack, тому серії не буде.";
                }
            }
        }

        private static IEnumerable<string> CheckCharacter(CharacterDefinition character)
        {
            if (character.Prefab == null) yield return "не вибрано Prefab.";
            if (character.StartingAbilities.Contains(null)) yield return "у Starting Abilities є порожній рядок.";
            if (character.StartingCombos.Contains(null)) yield return "у Starting Combos є порожній рядок.";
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
