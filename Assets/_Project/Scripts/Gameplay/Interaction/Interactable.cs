using System;
using UnityEngine;

namespace UnderWorld.Gameplay.Interaction
{
    /// <summary>
    /// Base of all objects to interact with. Holds what they share; a subclass decides what the interaction does.
    /// </summary>
    public abstract class Interactable : MonoBehaviour, IInteractable
    {
        [SerializeField, Tooltip("Where the character has to reach. Empty: the collider of this object.")]
        private Collider _area;
        [SerializeField, Tooltip("Where the prompt is shown. Empty: this object.")]
        private Transform _promptPoint;

        public event Action<InteractionEvent> Happened;

        public abstract string Prompt { get; }

        public Vector3 PromptPoint => _promptPoint != null ? _promptPoint.position : transform.position;

        protected virtual void Awake()
        {
            if (_area == null) _area = GetComponent<Collider>();
            if (_area == null) throw new InvalidOperationException($"{name}: interaction area is not set.");
        }

        public Vector3 GetClosestPoint(Vector3 from) => _area.ClosestPoint(from);

        public virtual bool CanInteract(GameObject user) => isActiveAndEnabled;

        public void Interact(GameObject user)
        {
            if (!CanInteract(user)) return;

            OnInteract(user);
            Raise(InteractionEventKind.Used, user);
        }

        protected abstract void OnInteract(GameObject user);

        protected void Raise(InteractionEventKind kind, GameObject user) =>
            Happened?.Invoke(new InteractionEvent(kind, this, user));
    }
}
