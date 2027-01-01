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

        public string DisplayName => _displayName;
        public Character Prefab => _prefab;
        public CombatantSettings Combat => _combat;
    }
}
