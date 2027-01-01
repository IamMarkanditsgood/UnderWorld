using UnderWorld.Core.Combat;
using UnityEngine;

namespace UnderWorld.Gameplay.Combat
{
    /// <summary>Prototype feedback: paints the body for a moment when it loses health or blocks a hit.</summary>
    [RequireComponent(typeof(CombatantBody))]
    public sealed class HitFlash : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer[] _renderers;
        [SerializeField] private Color _hitColor = Color.white;
        [SerializeField] private Color _blockColor = new Color(0.4f, 0.8f, 1f);
        [SerializeField, Min(0.01f)] private float _duration = 0.1f;

        private Combatant _combatant;
        private MaterialPropertyBlock _paint;
        private float _timeLeft;

        // Start, because a character sets its combatant during Awake or right after creation.
        private void Start()
        {
            _paint = new MaterialPropertyBlock();
            _combatant = GetComponent<CombatantBody>().Combatant;
            _combatant.Damaged += OnDamaged;
        }

        private void OnDestroy()
        {
            if (_combatant != null) _combatant.Damaged -= OnDamaged;
        }

        private void Update()
        {
            if (_timeLeft <= 0f) return;

            _timeLeft -= Time.deltaTime;
            if (_timeLeft <= 0f) SetPaint(null);
        }

        private void OnDamaged(Damage damage, float lostHealth)
        {
            bool isBlocked = lostHealth <= 0f || _combatant.HasTag(StatusTags.Blocking);
            _paint.SetColor(BaseColor, isBlocked ? _blockColor : _hitColor);
            _timeLeft = _duration;
            SetPaint(_paint);
        }

        private void SetPaint(MaterialPropertyBlock paint)
        {
            foreach (Renderer target in _renderers) target.SetPropertyBlock(paint);
        }
    }
}
