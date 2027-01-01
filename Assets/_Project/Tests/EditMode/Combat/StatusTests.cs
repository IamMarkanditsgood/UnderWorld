using NUnit.Framework;
using UnderWorld.Core.Combat;

namespace UnderWorld.Tests.Combat
{
    public sealed class StatusTests
    {
        private static readonly StatusSpec Burn =
            new StatusSpec("burn", duration: 3f, tags: StatusTags.Burning, tickInterval: 1f, damagePerTick: 5f);

        private Combatant _combatant;

        [SetUp]
        public void SetUp()
        {
            _combatant = new Combatant(Team.Enemy, 100f);
            _combatant.Stats.SetBase(StatType.MoveSpeed, 4f);
        }

        [Test]
        public void PeriodicDamage_TicksForWholeDuration_ThenExpires()
        {
            _combatant.AddStatus(Burn);

            for (int i = 0; i < 20; i++) _combatant.Tick(0.25f);

            Assert.AreEqual(85f, _combatant.Health.Current);
            Assert.IsFalse(_combatant.HasTag(StatusTags.Burning));
        }

        [Test]
        public void PeriodicDamage_LongFrame_DealsSameTotal()
        {
            _combatant.AddStatus(Burn);

            _combatant.Tick(10f);

            Assert.AreEqual(85f, _combatant.Health.Current);
        }

        [Test]
        public void Reapply_RefreshesDuration_WithoutStacking()
        {
            _combatant.AddStatus(Burn);
            _combatant.Tick(2f);
            _combatant.AddStatus(Burn);

            Assert.AreEqual(1, _combatant.Statuses.Items.Count);
            Assert.AreEqual(3f, _combatant.Statuses.Items[0].TimeLeft);
            Assert.AreEqual(1, _combatant.Statuses.Items[0].Stacks);
        }

        [Test]
        public void Modifiers_StackUpToLimit_AndDisappearTogether()
        {
            var slow = new StatusSpec("slow", duration: 1f, maxStacks: 2,
                modifiers: new[] { new StatModifier(StatType.MoveSpeed, ModifierKind.Multiply, 0.5f) });

            for (int i = 0; i < 3; i++) _combatant.AddStatus(slow);
            Assert.AreEqual(1f, _combatant.Stats.Get(StatType.MoveSpeed));

            _combatant.Tick(1f);
            Assert.AreEqual(4f, _combatant.Stats.Get(StatType.MoveSpeed));
        }

        [Test]
        public void DeathFromTick_WithSeveralStatuses_IsSafe()
        {
            _combatant.TakeDamage(new Damage(97f));
            _combatant.AddStatus(new StatusSpec("a", duration: 9f));
            _combatant.AddStatus(Burn);
            _combatant.AddStatus(new StatusSpec("b", duration: 9f));

            _combatant.Tick(1f);

            Assert.IsTrue(_combatant.IsDead);
            Assert.AreEqual(0, _combatant.Statuses.Items.Count);
        }
    }
}
