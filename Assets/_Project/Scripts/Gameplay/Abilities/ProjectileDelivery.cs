using System;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    [Serializable]
    public sealed class ProjectileDelivery : AbilityDelivery
    {
        [SerializeField] private Projectile _prefab;
        [SerializeField, Min(0.1f)] private float _speed = 15f;
        [SerializeField, Min(0.1f)] private float _maxDistance = 20f;

        public override void Execute(AbilityContext context)
        {
            if (_prefab == null)
            {
                Debug.LogError($"{context.Definition.name}: projectile prefab is not set.", context.Definition);
                return;
            }

            context.Projectiles.Get(_prefab).Launch(context, _speed, _maxDistance);
        }
    }
}
