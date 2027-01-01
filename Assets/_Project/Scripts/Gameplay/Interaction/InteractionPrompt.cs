using System;
using UnityEngine;

namespace UnderWorld.Gameplay.Interaction
{
    /// <summary>Prototype prompt: a text above the focused object, always turned to the camera.</summary>
    [RequireComponent(typeof(TextMesh), typeof(MeshRenderer))]
    public sealed class InteractionPrompt : MonoBehaviour
    {
        [SerializeField, Tooltip("{0} is the prompt of the object.")] private string _format = "[E] {0}";

        private TextMesh _text;
        private MeshRenderer _renderer;
        private Transform _camera;
        private InteractionFocus _focus;
        private string _shownPrompt;

        private void Awake()
        {
            _text = GetComponent<TextMesh>();
            _renderer = GetComponent<MeshRenderer>();
            _renderer.enabled = false;
            _camera = Camera.main.transform;
        }

        public void Initialize(InteractionFocus focus)
        {
            if (focus == null) throw new ArgumentNullException(nameof(focus));
            _focus = focus;
        }

        private void LateUpdate()
        {
            IInteractable target = _focus != null ? _focus.Current : null;
            _renderer.enabled = target != null;
            if (target == null) return;

            transform.SetPositionAndRotation(target.PromptPoint, _camera.rotation);

            // The text mesh is rebuilt on every assignment.
            if (target.Prompt == _shownPrompt) return;
            _shownPrompt = target.Prompt;
            _text.text = string.Format(_format, _shownPrompt);
        }
    }
}
