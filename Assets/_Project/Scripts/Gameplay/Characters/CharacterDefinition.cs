using System;
using System.Collections.Generic;
using UnderWorld.Gameplay.Abilities;
using UnderWorld.Gameplay.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Characters
{
    /// <summary>
    /// One kind of character: its prefab and balance numbers. Shared by all its instances, never changes in play.
    /// </summary>
    [CreateAssetMenu(menuName = "UnderWorld/Character Definition")]
    public sealed class CharacterDefinition : ScriptableObject
    {
        [SerializeField] private string _displayName;
        [SerializeField] private Character _prefab;
        [SerializeField] private CombatantSettings _combat = new CombatantSettings();
        [SerializeField] private AbilityDefinition[] _startingAbilities = Array.Empty<AbilityDefinition>();
        [SerializeField] private ComboDefinition[] _startingCombos = Array.Empty<ComboDefinition>();

        public string DisplayName => _displayName;
        public Character Prefab => _prefab;
        public CombatantSettings Combat => _combat;
        public IReadOnlyList<AbilityDefinition> StartingAbilities => _startingAbilities;
        public IReadOnlyList<ComboDefinition> StartingCombos => _startingCombos;
    }
}
