using System;
using UnderWorld.Core.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Combat
{
    /// <summary>Balance numbers of a combatant. Embed it in a config asset or a component.</summary>
    [Serializable]
    public sealed class CombatantSettings
    {
        [SerializeField] private Team _team = Team.Neutral;
        [SerializeField, Min(1f)] private float _maxHealth = 100f;
        [SerializeField, Min(0f)] private float _maxMana;
        [SerializeField, Min(0f)] private float _manaPerSecond;
        [SerializeField, Min(0f)] private float _maxStamina;
        [SerializeField, Min(0f)] private float _staminaPerSecond;
        [SerializeField, Min(0f), Tooltip("Meters per second.")] private float _moveSpeed;
        [SerializeField, Min(0f)] private float _armor;

        public Combatant Create()
        {
            var combatant = new Combatant(_team, _maxHealth);
            combatant.Resources.Configure(ResourceType.Mana, _maxMana, _manaPerSecond);
            combatant.Resources.Configure(ResourceType.Stamina, _maxStamina, _staminaPerSecond);
            combatant.Stats.SetBase(StatType.MoveSpeed, _moveSpeed);
            combatant.Stats.SetBase(StatType.Armor, _armor);
            return combatant;
        }
    }
}
