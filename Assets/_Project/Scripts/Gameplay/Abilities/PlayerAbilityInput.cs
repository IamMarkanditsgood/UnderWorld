using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>
    /// Turns buttons into ability requests. The player's brain calls it every frame.
    /// The action map itself is switched on and off by the player's input reader.
    /// </summary>
    public sealed class PlayerAbilityInput : MonoBehaviour
    {
        [SerializeField] private InputActionAsset _actions;
        [SerializeField] private Binding[] _bindings = Array.Empty<Binding>();

        private void Awake()
        {
            if (_actions == null) throw new InvalidOperationException($"{name}: input actions are not set.");
            foreach (Binding binding in _bindings) binding.Resolve(_actions);
        }

        public void Think(CharacterAbilities abilities, Vector3 aimPoint)
        {
            abilities.AimPoint = aimPoint;

            for (int i = 0; i < _bindings.Length; i++)
            {
                Binding binding = _bindings[i];
                bool isRequested = binding.RepeatsWhileHeld
                    ? binding.Action.IsPressed()
                    : binding.Action.WasPressedThisFrame();

                if (isRequested) abilities.TryActivate(binding.Ability, aimPoint);
                if (binding.Action.WasReleasedThisFrame()) abilities.Release(binding.Ability);
            }
        }

        [Serializable]
        private sealed class Binding
        {
            [SerializeField, Tooltip("Map and action, e.g. Player/AbilityPrimary.")] private string _actionName;
            [SerializeField] private AbilityDefinition _ability;
            [SerializeField, Tooltip("Keep attacking while the button is down.")] private bool _repeatsWhileHeld;

            public InputAction Action { get; private set; }
            public AbilityDefinition Ability => _ability;
            public bool RepeatsWhileHeld => _repeatsWhileHeld;

            public void Resolve(InputActionAsset actions)
            {
                if (_ability == null) throw new InvalidOperationException($"{_actionName}: ability is not set.");
                Action = actions.FindAction(_actionName, throwIfNotFound: true);
            }
        }
    }
}
