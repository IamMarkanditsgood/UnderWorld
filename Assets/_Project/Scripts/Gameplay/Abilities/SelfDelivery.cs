using System;

namespace UnderWorld.Gameplay.Abilities
{
    [Serializable]
    public sealed class SelfDelivery : AbilityDelivery
    {
        public override void Execute(AbilityContext context)
        {
            context.ApplyEffects(context.Source, context.Position);
        }
    }
}
