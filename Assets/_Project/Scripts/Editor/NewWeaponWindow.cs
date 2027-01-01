using System;
using UnderWorld.Gameplay.Weapons;
using UnityEditor;
using UnityEngine;

namespace UnderWorld.Editor
{
    /// <summary>Asks a designer for a name and creates a ready weapon from an existing one.</summary>
    public sealed class NewWeaponWindow : ScriptableWizard
    {
        [SerializeField, Tooltip("Латинськими літерами, без пробілів, напр. Halberd.")] private string _name = "";
        [SerializeField, Tooltip("Як зброя називається у грі.")] private string _displayName = "";
        [SerializeField, Tooltip("З якої зброї зробити копію.")] private WeaponDefinition _copyFrom;

        [MenuItem("UnderWorld/New Weapon...")]
        private static void Open() => DisplayWizard<NewWeaponWindow>("New Weapon", "Create").OnWizardUpdate();

        private void OnWizardUpdate()
        {
            helpString = "Створює зброю з ударами, комбо та префабами. Далі зміни її числа й модель.";
            errorString = FindMistake();
            isValid = errorString.Length == 0;
        }

        private string FindMistake()
        {
            if (!WeaponCopier.IsValidName(_name)) return "Name: латинські літери без пробілів, перша велика.";
            if (_copyFrom == null) return "Вибери зброю в Copy From, напр. Sword.";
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
                EditorUtility.DisplayDialog("New Weapon", $"Зброю не створено. {exception.Message}", "OK");
            }
        }
    }
}
