using System;
using UnityEngine;
using UnityEngine.Events;

namespace UnderWorld.Gameplay.Interaction
{
    /// <summary>
    /// Watches one object and gives commands to others: animations, effects, doors, NPCs.
    /// Set up in the Inspector, so the object itself never knows who reacts to it.
    /// </summary>
    public sealed class InteractionObserver : MonoBehaviour
    {
        [SerializeField] private Interactable _source;
        [SerializeField] private Reaction[] _reactions = Array.Empty<Reaction>();

        private void OnEnable()
        {
            if (_source == null) throw new InvalidOperationException($"{name}: nothing to observe, source is not set.");
            _source.Happened += React;
        }

        private void OnDisable()
        {
            if (_source != null) _source.Happened -= React;
        }

        private void React(InteractionEvent interaction)
        {
            foreach (Reaction reaction in _reactions)
            {
                if (reaction.When == interaction.Kind) reaction.Do.Invoke();
            }
        }

        [Serializable]
        private sealed class Reaction
        {
            [SerializeField] private InteractionEventKind _when;
            [SerializeField] private UnityEvent _do = new UnityEvent();

            public InteractionEventKind When => _when;
            public UnityEvent Do => _do;
        }
    }
}
