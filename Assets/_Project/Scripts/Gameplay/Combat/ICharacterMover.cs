using UnityEngine;

namespace UnderWorld.Gameplay.Combat
{
    /// <summary>What combat effects may ask from a body that can move.</summary>
    public interface ICharacterMover
    {
        /// <summary>Normalized walking direction on the ground, zero while standing.</summary>
        Vector3 MoveDirection { get; }

        /// <summary>Moves instantly through characters up to the last free point before a wall.</summary>
        /// <returns>False when there is nowhere to move.</returns>
        bool TryTeleport(Vector3 offset);

        void AddImpulse(Vector3 velocity);
    }
}
