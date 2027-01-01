using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnderWorld.Gameplay.Abilities;
using UnderWorld.Gameplay.Weapons;
using UnityEditor;
using Object = UnityEngine.Object;

namespace UnderWorld.Editor
{
    /// <summary>
    /// Makes a new weapon out of an existing one. Everything that belongs to the weapon is copied and linked
    /// together, so editing the new weapon never changes the old one. Statuses and projectiles stay shared.
    /// </summary>
    public static class WeaponCopier
    {
        public static bool IsValidName(string name) => name != null && Regex.IsMatch(name, "^[A-Z][A-Za-z0-9]*$");

        /// <param name="name">Start of the new asset names, in Latin letters.</param>
        public static WeaponDefinition Copy(WeaponDefinition source, string name, string displayName)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (!IsValidName(name)) throw new ArgumentException($"\"{name}\" cannot be an asset name.", nameof(name));

            // The files are copied as text, so unsaved edits must reach the disk first.
            AssetDatabase.SaveAssets();

            Dictionary<string, string> paths = FindOwnAssets(source)
                .Select(AssetDatabase.GetAssetPath)
                .Where(path => !string.IsNullOrEmpty(path))
                .Distinct()
                .ToDictionary(path => path, path => GetNewPath(path, source.name, name));

            string taken = paths.Values.FirstOrDefault(File.Exists);
            if (taken != null) throw new InvalidOperationException($"{taken} already exists.");

            foreach (KeyValuePair<string, string> path in paths)
            {
                if (!AssetDatabase.CopyAsset(path.Key, path.Value)) throw new IOException($"Cannot create {path.Value}.");
            }

            Dictionary<string, string> guids = paths.ToDictionary(
                path => AssetDatabase.AssetPathToGUID(path.Key), path => AssetDatabase.AssetPathToGUID(path.Value));
            foreach (KeyValuePair<string, string> path in paths)
            {
                string text = ReplaceGuids(File.ReadAllText(path.Value), guids);
                string oldName = Path.GetFileNameWithoutExtension(path.Key);
                string newName = Path.GetFileNameWithoutExtension(path.Value);
                File.WriteAllText(path.Value, ReplaceName(text, oldName, newName));
            }
            foreach (string path in paths.Values) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            var weapon = AssetDatabase.LoadAssetAtPath<WeaponDefinition>(paths[AssetDatabase.GetAssetPath(source)]);
            using (var serialized = new SerializedObject(weapon))
            {
                serialized.FindProperty("_displayName").stringValue = displayName;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            AssetDatabase.SaveAssets();
            return weapon;
        }

        /// <summary>SwordSlash1 of the Sword becomes HalberdSlash1, and Cleave becomes HalberdCleave.</summary>
        public static string GetNewName(string assetName, string oldWeapon, string newWeapon)
        {
            return assetName.StartsWith(oldWeapon, StringComparison.Ordinal)
                ? newWeapon + assetName.Substring(oldWeapon.Length)
                : newWeapon + assetName;
        }

        public static string ReplaceGuids(string text, IReadOnlyDictionary<string, string> guids)
        {
            return Regex.Replace(text, "guid: ([0-9a-f]{32})", match =>
                guids.TryGetValue(match.Groups[1].Value, out string guid) ? $"guid: {guid}" : match.Value);
        }

        // Git on Windows may have saved the file with \r\n line ends.
        public static string ReplaceName(string text, string oldName, string newName)
        {
            string pattern = $@"^(\s*m_Name: ){Regex.Escape(oldName)}(?=\r?$)";
            return Regex.Replace(text, pattern, "${1}" + newName, RegexOptions.Multiline);
        }

        private static string GetNewPath(string path, string oldWeapon, string newWeapon)
        {
            string file = GetNewName(Path.GetFileNameWithoutExtension(path), oldWeapon, newWeapon);
            return $"{Path.GetDirectoryName(path).Replace('\\', '/')}/{file}{Path.GetExtension(path)}";
        }

        private static IEnumerable<Object> FindOwnAssets(WeaponDefinition weapon)
        {
            var abilities = new List<AbilityDefinition> { weapon.Attack };
            abilities.AddRange(weapon.Abilities);
            foreach (ComboDefinition combo in weapon.Combos.Where(combo => combo != null))
            {
                yield return combo;
                foreach (ComboDefinition.Step step in combo.Steps)
                {
                    abilities.Add(step.After);
                    abilities.Add(step.Request);
                    abilities.Add(step.Next);
                }
            }

            foreach (AbilityDefinition ability in abilities.Where(ability => ability != null).Distinct())
            {
                yield return ability;
                yield return ability.ActiveVisual;
                yield return ability.EndVisual;
            }

            yield return weapon;
            yield return weapon.HeldPrefab;
            yield return weapon.PickupPrefab;
        }
    }
}
