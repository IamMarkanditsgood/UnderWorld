using System;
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
            return character;
        }
    }
}
