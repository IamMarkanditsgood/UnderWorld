using System.Linq;
using UnderWorld.Gameplay.Abilities;
using UnderWorld.Gameplay.Characters;
using UnderWorld.Gameplay.Weapons;
using UnityEditor;

namespace UnderWorld.Editor
{
    /// <summary>The usual Inspector with the mistakes of the config shown above its fields.</summary>
    public abstract class ConfigInspector : UnityEditor.Editor
    {
        private string[] _problems;

        protected virtual void OnEnable()
        {
            Refresh();
            // A fix in another asset can solve the problem here.
            EditorApplication.projectChanged += Refresh;
            Undo.undoRedoPerformed += Refresh;
        }

        protected virtual void OnDisable()
        {
            EditorApplication.projectChanged -= Refresh;
            Undo.undoRedoPerformed -= Refresh;
        }

        public override void OnInspectorGUI()
        {
            foreach (string problem in _problems) EditorGUILayout.HelpBox(problem, MessageType.Warning);

            EditorGUI.BeginChangeCheck();
            DrawDefaultInspector();
            if (EditorGUI.EndChangeCheck()) Refresh();
        }

        private void Refresh()
        {
            _problems = target == null ? new string[0] : ConfigChecker.FindProblems(target).ToArray();
            Repaint();
        }
    }

    [CustomEditor(typeof(ComboDefinition))]
    public sealed class ComboInspector : ConfigInspector
    {
    }

    [CustomEditor(typeof(StatusDefinition))]
    public sealed class StatusInspector : ConfigInspector
    {
    }

    [CustomEditor(typeof(WeaponDefinition))]
    public sealed class WeaponInspector : ConfigInspector
    {
    }

    [CustomEditor(typeof(CharacterDefinition))]
    public sealed class CharacterInspector : ConfigInspector
    {
    }
}
