namespace UnderWorld.Core.Combat
{
    public readonly struct StatModifier
    {
        public StatType Stat { get; }
        public ModifierKind Kind { get; }
        public float Value { get; }

        public StatModifier(StatType stat, ModifierKind kind, float value)
        {
            Stat = stat;
            Kind = kind;
            Value = value;
        }
    }
}
