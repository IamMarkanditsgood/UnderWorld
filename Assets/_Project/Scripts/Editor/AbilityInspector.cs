using UnderWorld.Gameplay.Abilities;
using UnderWorld.Gameplay.Characters.Player;
using UnityEditor;
using UnityEngine;

namespace UnderWorld.Editor
{
    /// <summary>
    /// Draws the area of a melee ability in the Scene view while its asset is selected:
    /// around the player in Play Mode, otherwise in the middle of the view.
    /// </summary>
    [CustomEditor(typeof(AbilityDefinition))]
    public sealed class AbilityInspector : ConfigInspector
    {
        private static readonly Color Fill = new Color(1f, 0.3f, 0.1f, 0.2f);
        private static readonly Color Outline = new Color(1f, 0.3f, 0.1f, 1f);

        protected override void OnEnable()
        {
            base.OnEnable();
            SceneView.duringSceneGui += DrawArea;
        }

        protected override void OnDisable()
        {
            SceneView.duringSceneGui -= DrawArea;
            base.OnDisable();
        }

        public override void OnInspectorGUI()
        {
            EditorGUI.BeginChangeCheck();
            base.OnInspectorGUI();
            if (EditorGUI.EndChangeCheck()) SceneView.RepaintAll();
        }

        private void DrawArea(SceneView view)
        {
            var ability = target as AbilityDefinition;
            if (ability == null || !(ability.Delivery is MeleeDelivery melee)) return;

            PlayerBrain player = Application.isPlaying ? FindFirstObjectByType<PlayerBrain>() : null;
            Vector3 center = player != null ? player.transform.position : view.pivot;
            Vector3 forward = player != null ? player.transform.forward : Vector3.forward;
            Vector3 from = Quaternion.Euler(0f, -melee.Angle * 0.5f, 0f) * forward;
            Vector3 to = Quaternion.Euler(0f, melee.Angle * 0.5f, 0f) * forward;

            Handles.color = Fill;
            Handles.DrawSolidArc(center, Vector3.up, from, melee.Angle, melee.Range);
            Handles.color = Outline;
            Handles.DrawWireArc(center, Vector3.up, from, melee.Angle, melee.Range);
            Handles.DrawLine(center, center + from * melee.Range);
            Handles.DrawLine(center, center + to * melee.Range);
            Handles.Label(center + forward * melee.Range, $"{melee.Range:0.##} m, {melee.Angle:0}°");
        }
    }
}
