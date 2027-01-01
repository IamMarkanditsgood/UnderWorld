using System;
using UnderWorld.Gameplay.Weapons;
using UnityEditor;
using UnityEngine;

namespace UnderWorld.Editor
{
    /// <summary>Asks a designer for a name and creates a ready weapon from an existing one.</summary>
    public sealed class NewWeaponWindow : ScriptableWizard
    {
        [SerializeField, Tooltip("Latin letters without spaces, e.g. Halberd.")] private string _name = "";
        [SerializeField, Tooltip("The name shown in the game.")] private string _displayName = "";
        [SerializeField, Tooltip("The weapon to copy.")] private WeaponDefinition _copyFrom;

        [MenuItem("UnderWorld/New Weapon...")]
        private static void Open() => DisplayWizard<NewWeaponWindow>("New Weapon", "Create").OnWizardUpdate();

        private void OnWizardUpdate()
        {
            helpString = "Creates a weapon with its attacks, combos and prefabs. Then change its numbers and model.";
            errorString = FindMistake();
            isValid = errorString.Length == 0;
        }

        private string FindMistake()
        {
            if (!WeaponCopier.IsValidName(_name)) return "Name: Latin letters without spaces, starting with a capital.";
            if (_copyFrom == null) return "Choose a weapon in Copy From, e.g. Sword.";
            return "";
        }

        private void OnWizardCreate()
        {
            string displayName = string.IsNullOrWhiteSpace(_displayName) ? _name : _displayName;
            try
            {
                WeaponDefinition weapon = WeaponCopier.Copy(_copyFrom, _name, displayName);
                Selection.activeObject = weapon;
                EditorGUIUtility.PingObject(weapon);
            }
            catch (InvalidOperationException exception)
            {
                EditorUtility.DisplayDialog("New Weapon", $"The weapon was not created. {exception.Message}", "OK");
            }
        }
    }
}
