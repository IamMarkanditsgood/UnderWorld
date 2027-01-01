using System;
using UnderWorld.Gameplay.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Abilities
{
    /// <summary>Flies straight and applies the effects of its ability to the first valid target or stops at a wall.</summary>
    public sealed class Projectile : MonoBehaviour
    {
        private const int MaxHits = 16;
        private static readonly RaycastHit[] Hits = new RaycastHit[MaxHits];

        [SerializeField, Min(0.01f)] private float _radius = 0.2f;
        [SerializeField] private LayerMask _layers = ~0;
        [SerializeField] private TimedVisual _impactVisual;

        private AbilityContext _context;
        private Vector3 _direction;
        private float _speed;
        private float _distanceLeft;

        /// <summary>Set by the pool.</summary>
        internal Action<Projectile> Completed { get; set; }

        public void Launch(AbilityContext context, float speed, float maxDistance)
        {
            _context = context;
            _direction = context.Direction;
            _speed = speed;
            _distanceLeft = maxDistance;
            transform.SetPositionAndRotation(context.MuzzlePosition, Quaternion.LookRotation(_direction));
        }

        private void Update()
        {
            float distance = Mathf.Min(_speed * Time.deltaTime, _distanceLeft);
            if (TryFindHit(distance, out CombatantBody target, out Vector3 point))
            {
                if (_impactVisual != null) Instantiate(_impactVisual, point, transform.rotation);
                if (target != null) _context.ApplyEffects(target, point);
                Complete();
                return;
            }

            transform.position += _direction * distance;
            _distanceLeft -= distance;
            if (_distanceLeft <= 0f) Complete();
        }

        /// <param name="target">Null when the projectile hit a wall.</param>
        private bool TryFindHit(float distance, out CombatantBody target, out Vector3 point)
        {
            target = null;
            point = default;
            float nearest = float.PositiveInfinity;
            int count = Physics.SphereCastNonAlloc(
                transform.position, _radius, _direction, Hits, distance, _layers, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = Hits[i];
                if (hit.distance >= nearest) continue;

                // Allies, corpses and the shooter do not stop the projectile.
                var body = hit.collider.GetComponentInParent<CombatantBody>();
                if (body != null && !_context.CanTarget(body)) continue;

                nearest = hit.distance;
                target = body;
                point = transform.position + _direction * hit.distance;
            }

            return nearest < float.PositiveInfinity;
        }

        private void Complete()
        {
            _context = null;
            if (Completed != null) Completed(this);
            else Destroy(gameObject);
        }
    }
}
