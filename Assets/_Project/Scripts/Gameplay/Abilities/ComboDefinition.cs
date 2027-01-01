using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>Transitions between abilities: a sword series or a combo of different abilities.</summary>
    [CreateAssetMenu(menuName = "UnderWorld/Combo", fileName = "Combo")]
    public sealed class ComboDefinition : ScriptableObject
    {
        [SerializeField] private Step[] _steps = Array.Empty<Step>();

        public IReadOnlyList<Step> Steps => _steps;

        /// <summary>Checks references that the Inspector cannot enforce.</summary>
        public void Validate()
        {
            foreach (Step step in _steps)
            {
                if (step.After == null || step.Request == null || step.Next == null)
                {
                    throw new InvalidOperationException($"{name}: one of the steps misses an ability.");
                }
                step.After.Validate();
                step.Request.Validate();
                step.Next.Validate();
            }
        }

        [Serializable]
        public sealed class Step
        {
            [SerializeField, Tooltip("The ability that was just performed.")] private AbilityDefinition _after;
            [SerializeField, Tooltip("The ability the character asks for.")] private AbilityDefinition _request;
            [SerializeField, Tooltip("The ability performed instead.")] private AbilityDefinition _next;
            [SerializeField, Min(0.01f), Tooltip("Seconds to ask, from the start of the recovery.")]
            private float _window = 0.6f;

            public AbilityDefinition After => _after;
            public AbilityDefinition Request => _request;
            public AbilityDefinition Next => _next;
            public float Window => _window;
        }
    }
}
