using UnityEngine;

namespace UnderWorld.Gameplay.Interaction
{
    /// <summary>
    /// Picks the one object the player would interact with now: among those within reach,
    /// the nearest to the cursor. The prompt and the button always mean the same object.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Interactor))]
    public sealed class InteractionFocus : MonoBehaviour
    {
        private const int MaxColliders = 32;
        private static readonly Collider[] Buffer = new Collider[MaxColliders];

        [SerializeField] private LayerMask _layers = Physics.DefaultRaycastLayers;

        private Interactor _interactor;
        private IInteractable _current;

        /// <summary>Null when there is nothing to interact with.</summary>
        public IInteractable Current => _interactor.CanInteractWith(_current) ? _current : null;

        private void Awake() => _interactor = GetComponent<Interactor>();

        public void Refresh(Vector3 aimPoint)
        {
            int count = Physics.OverlapSphereNonAlloc(
                _interactor.Chest, _interactor.Reach, Buffer, _layers, QueryTriggerInteraction.Collide);

            _current = null;
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                var candidate = Buffer[i].GetComponentInParent<IInteractable>();
                if (candidate == null || candidate == _current) continue;

                float distance = GetFlatSqrDistance(candidate.GetClosestPoint(aimPoint), aimPoint);
                if (distance >= nearest || !_interactor.CanInteractWith(candidate)) continue;
                nearest = distance;
                _current = candidate;
            }
        }

        private static float GetFlatSqrDistance(Vector3 a, Vector3 b)
        {
            Vector3 offset = a - b;
            offset.y = 0f;
            return offset.sqrMagnitude;
        }
    }
}
