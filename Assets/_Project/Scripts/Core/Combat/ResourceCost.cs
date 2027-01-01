namespace UnderWorld.Core.Combat
{
    public readonly struct ResourceCost
    {
        public ResourceType Type { get; }
        public float Amount { get; }

        public ResourceCost(ResourceType type, float amount)
        {
            Type = type;
            Amount = amount;
        }
    }
}
