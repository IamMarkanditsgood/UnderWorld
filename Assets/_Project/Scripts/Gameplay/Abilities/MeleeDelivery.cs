using System;
using System.Collections.Generic;
using UnderWorld.Gameplay.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>Hits everyone in a sector in front of the character: wide for a sword, narrow and long for a spear.</summary>
    [Serializable]
    public sealed class MeleeDelivery : AbilityDelivery
    {
        private const int MaxColliders = 64;
        private static readonly Collider[] Buffer = new Collider[MaxColliders];

        [SerializeField, Min(0.1f)] private float _range = 2.5f;
        [SerializeField, Range(1f, 360f)] private float _angle = 120f;
        [SerializeField] private LayerMask _layers = ~0;

        public float Range => _range;
        public float Angle => _angle;

        public override void Execute(AbilityContext context)
        {
            Vector3 center = context.Position;
            center.y = context.MuzzlePosition.y;
            int count = Physics.OverlapSphereNonAlloc(
                center, _range, Buffer, _layers, QueryTriggerInteraction.Ignore);

            // Effects can start other abilities, so targets are collected before the shared buffer is reused.
            var targets = new List<CombatantBody>();
            for (int i = 0; i < count; i++)
            {
                var body = Buffer[i].GetComponentInParent<CombatantBody>();
                if (body == null || targets.Contains(body) || !context.CanTarget(body)) continue;
                if (IsInSector(context, body.transform.position)) targets.Add(body);
            }

            for (int i = 0; i < targets.Count; i++)
            {
                context.ApplyEffects(targets[i], targets[i].transform.position);
            }
        }

        private bool IsInSector(AbilityContext context, Vector3 point)
        {
            Vector3 toTarget = point - context.Position;
            toTarget.y = 0f;
            return Vector3.Angle(context.Direction, toTarget) <= _angle * 0.5f;
        }
    }
}
