using System;
using UnderWorld.Gameplay.Abilities;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UnderWorld.Gameplay.Characters
{
    /// <summary>
    /// The only place that assembles a ready character from its definition.
    /// </summary>
    public sealed class CharacterFactory
    {
        public Character Create(CharacterDefinition definition, Vector3 position, Quaternion rotation)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            if (definition.Prefab == null)
            {
                throw new ArgumentException($"{definition.name}: prefab is not assigned.", nameof(definition));
            }

            Character character = Object.Instantiate(definition.Prefab, position, rotation);
            character.name = definition.DisplayName;
            character.Initialize(definition.Combat.Create());

            foreach (AbilityDefinition ability in definition.StartingAbilities) character.Abilities.Grant(ability);
            foreach (ComboDefinition combo in definition.StartingCombos) character.Abilities.Grant(combo);
            return character;
        }
    }
}
