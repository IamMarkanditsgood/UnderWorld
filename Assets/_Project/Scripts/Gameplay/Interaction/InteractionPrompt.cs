using System;
using UnityEngine;

namespace UnderWorld.Gameplay.Interaction
{
    /// <summary>Prototype prompt: a text above the focused object, always turned to the camera.</summary>
    public sealed class InteractionPrompt : MonoBehaviour
    {
        [SerializeField, Tooltip("{0} is the prompt of the object.")] private string _format = "[E] {0}";
        [SerializeField, Tooltip("The text and its shadow.")] private TextMesh[] _texts = Array.Empty<TextMesh>();
        [SerializeField, Min(0f), Tooltip("Metres. The text stays above this height of the player on the screen.")]
        private float _headHeight = 3f;

        private Transform _camera;
        private InteractionFocus _focus;
        private string _shownPrompt;

        private void Awake()
        {
            _camera = Camera.main.transform;
            SetVisible(false);
        }

        public void Initialize(InteractionFocus focus)
        {
            if (focus == null) throw new ArgumentNullException(nameof(focus));
            _focus = focus;
        }

        private void LateUpdate()
        {
            IInteractable target = _focus != null ? _focus.Current : null;
            SetVisible(target != null);
            if (target == null) return;

            transform.SetPositionAndRotation(GetPosition(target.PromptPoint), _camera.rotation);

            // The text mesh is rebuilt on every assignment.
            if (target.Prompt == _shownPrompt) return;
            _shownPrompt = target.Prompt;
            string text = string.Format(_format, _shownPrompt);
            foreach (TextMesh mesh in _texts) mesh.text = text;
        }

        // A player behind the object is higher on the screen, so the text is lifted above the head.
        private Vector3 GetPosition(Vector3 promptPoint)
        {
            Vector3 head = _focus.transform.position + Vector3.up * _headHeight;
            float lift = Vector3.Dot(head - promptPoint, _camera.up);
            return promptPoint + _camera.up * Mathf.Max(0f, lift);
        }

        private void SetVisible(bool isVisible)
        {
            foreach (TextMesh mesh in _texts) mesh.gameObject.SetActive(isVisible);
        }
    }
}
