using UnderWorld.Core.Combat;
using UnderWorld.Gameplay.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Interaction
{
    /// <summary>
    /// Lets a character interact with the world. The same for the player and NPCs:
    /// only the choice of the target differs, and it is made by the brain.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CombatantBody))]
    public sealed class Interactor : MonoBehaviour
    {
        private const float ChestHeight = 1f;

        [SerializeField, Min(0.1f), Tooltip("Metres from the chest to the nearest point of the object.")]
        private float _reach = 2f;
        [SerializeField, Tooltip("Nothing can be reached through these.")]
        private LayerMask _obstacles = Physics.DefaultRaycastLayers;

        private CombatantBody _body;

        public float Reach => _reach;
        public Vector3 Chest => transform.position + Vector3.up * ChestHeight;

        private bool CanAct
        {
            get
            {
                Combatant combatant = _body.Combatant;
                return combatant != null && !combatant.IsDead && !combatant.HasTag(StatusTags.Stunned);
            }
        }

        private void Awake() => _body = GetComponent<CombatantBody>();

        public bool CanInteractWith(IInteractable target)
        {
            // A destroyed Unity object behind an interface is not equal to a plain null.
            if (target == null || (target is Object unityObject && unityObject == null)) return false;
            return CanAct && target.CanInteract(gameObject) && IsWithinReach(target);
        }

        /// <returns>False when the target is missing, too far, behind a wall or does not allow it.</returns>
        public bool TryInteract(IInteractable target)
        {
            if (!CanInteractWith(target)) return false;

            target.Interact(gameObject);
            return true;
        }

        private bool IsWithinReach(IInteractable target)
        {
            Vector3 point = target.GetClosestPoint(Chest);
            if ((point - Chest).sqrMagnitude > _reach * _reach) return false;

            bool isBlocked = Physics.Linecast(Chest, point, out RaycastHit hit, _obstacles, QueryTriggerInteraction.Ignore);
            return !isBlocked || hit.collider.GetComponentInParent<IInteractable>() == target;
        }
    }
}
