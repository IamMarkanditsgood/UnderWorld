using System;
using UnderWorld.Gameplay.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    [Serializable]
    public sealed class ApplyStatusEffect : AbilityEffect
    {
        [SerializeField] private StatusDefinition _status;
        [SerializeField, Tooltip("Remove the status from the user when the active phase ends, e.g. a block.")]
        private bool _onlyWhileActive;

        public override void Apply(AbilityContext context, CombatantBody target)
        {
            if (_status == null)
            {
                Debug.LogError($"{context.Definition.name}: status is not set.", context.Definition);
                return;
            }

            target.Combatant.AddStatus(_status.Spec, context.Source.Combatant);
        }

        public override void Deactivate(AbilityContext context)
        {
            if (_onlyWhileActive && _status != null) context.Source.Combatant.RemoveStatus(_status.Spec.Id);
        }
    }
}
