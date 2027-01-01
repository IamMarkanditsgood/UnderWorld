using System.Collections.Generic;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>Shows the visuals of abilities. Only listens, so the rules work without it.</summary>
    [RequireComponent(typeof(CharacterAbilities))]
    public sealed class AbilityPresenter : MonoBehaviour
    {
        private readonly Dictionary<AbilityDefinition, TimedVisual> _held =
            new Dictionary<AbilityDefinition, TimedVisual>();

        private CharacterAbilities _abilities;

        private void Awake() => _abilities = GetComponent<CharacterAbilities>();

        private void OnEnable()
        {
            _abilities.Activated += OnActivated;
            _abilities.Deactivated += OnDeactivated;
        }

        private void OnDisable()
        {
            _abilities.Activated -= OnActivated;
            _abilities.Deactivated -= OnDeactivated;

            foreach (TimedVisual visual in _held.Values)
            {
                if (visual != null) visual.Stop();
            }

            _held.Clear();
        }

        private void OnActivated(AbilityContext context)
        {
            TimedVisual visual = Show(context.Definition.ActiveVisual, context);
            if (visual != null && visual.LivesUntilStopped) _held[context.Definition] = visual;
        }

        private void OnDeactivated(AbilityContext context)
        {
            if (_held.TryGetValue(context.Definition, out TimedVisual visual))
            {
                _held.Remove(context.Definition);
                if (visual != null) visual.Stop();
            }

            Show(context.Definition.EndVisual, context);
        }

        private TimedVisual Show(TimedVisual prefab, AbilityContext context)
        {
            if (prefab == null) return null;

            Quaternion rotation = Quaternion.LookRotation(context.Direction);
            TimedVisual visual = Instantiate(prefab, transform.position, rotation);
            if (visual.IsAttached) visual.transform.SetParent(transform, worldPositionStays: true);
            return visual;
        }
    }
}
