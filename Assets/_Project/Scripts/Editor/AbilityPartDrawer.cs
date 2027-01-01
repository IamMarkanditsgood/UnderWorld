using System;
using System.Collections.Generic;
using UnderWorld.Gameplay.Abilities;
using UnityEditor;
using UnityEngine;

namespace UnderWorld.Editor
{
    /// <summary>Adds a type menu to deliveries and effects, so abilities are assembled without code.</summary>
    [CustomPropertyDrawer(typeof(AbilityDelivery), true)]
    [CustomPropertyDrawer(typeof(AbilityEffect), true)]
    public sealed class AbilityPartDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var button = new Rect(position) { height = EditorGUIUtility.singleLineHeight };
            button.xMin += EditorGUIUtility.labelWidth;

            // Drawn first, so the click is not taken by the foldout underneath.
            string typeName = property.managedReferenceValue?.GetType().Name ?? "Choose type";
            if (EditorGUI.DropdownButton(button, new GUIContent(typeName), FocusType.Keyboard)) ShowMenu(button, property);

            EditorGUI.PropertyField(position, property, label, true);
        }

        private static void ShowMenu(Rect button, SerializedProperty property)
        {
            SerializedObject target = property.serializedObject;
            string path = property.propertyPath;
            var menu = new GenericMenu();

            foreach (Type type in GetTypes(property.managedReferenceFieldTypename))
            {
                Type selected = type;
                bool isCurrent = property.managedReferenceValue?.GetType() == type;
                menu.AddItem(new GUIContent(ObjectNames.NicifyVariableName(type.Name)), isCurrent, () =>
                {
                    target.Update();
                    target.FindProperty(path).managedReferenceValue = Activator.CreateInstance(selected);
                    target.ApplyModifiedProperties();
                });
            }

            menu.DropDown(button);
        }

        private static IEnumerable<Type> GetTypes(string fieldTypeName)
        {
            bool isDelivery = fieldTypeName.EndsWith(nameof(AbilityDelivery), StringComparison.Ordinal);
            Type baseType = isDelivery ? typeof(AbilityDelivery) : typeof(AbilityEffect);

            foreach (Type type in TypeCache.GetTypesDerivedFrom(baseType))
            {
                if (!type.IsAbstract) yield return type;
            }
        }
    }
}
