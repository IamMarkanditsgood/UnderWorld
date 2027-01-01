using NUnit.Framework;
using UnderWorld.Core.Combat;

namespace UnderWorld.Tests.Combat
{
    public sealed class CombatantTests
    {
        private Combatant _combatant;

        [SetUp]
        public void SetUp()
        {
            _combatant = new Combatant(Team.Enemy, 100f);
        }

        [Test]
        public void TakeDamage_ReducesByArmor()
        {
            _combatant.Stats.SetBase(StatType.Armor, 5f);

            Assert.AreEqual(15f, _combatant.TakeDamage(new Damage(20f)));
            Assert.AreEqual(20f, _combatant.TakeDamage(new Damage(20f, ignoresArmor: true)));
        }

        [Test]
        public void TakeDamage_ArmorAboveDamage_DoesNotHeal()
        {
            _combatant.Stats.SetBase(StatType.Armor, 50f);

            Assert.AreEqual(0f, _combatant.TakeDamage(new Damage(20f)));
            Assert.AreEqual(100f, _combatant.Health.Current);
        }

        [Test]
        public void Shield_AbsorbsFirst_ThenBreaks()
        {
            _combatant.AddStatus(new StatusSpec("shield", shield: 30f));

            Assert.AreEqual(0f, _combatant.TakeDamage(new Damage(20f)));
            Assert.AreEqual(10f, _combatant.TakeDamage(new Damage(20f)));
            Assert.AreEqual(0, _combatant.Statuses.Items.Count);
        }

        [Test]
        public void Blocking_LowersDamage_OnlyWhileActive()
        {
            var block = new StatusSpec("block", tags: StatusTags.Blocking,
                modifiers: new[] { new StatModifier(StatType.DamageTaken, ModifierKind.Multiply, 0.25f) });
            _combatant.AddStatus(block);

            Assert.IsTrue(_combatant.HasTag(StatusTags.Blocking));
            Assert.AreEqual(5f, _combatant.TakeDamage(new Damage(20f)));

            _combatant.RemoveStatus("block");
            Assert.AreEqual(20f, _combatant.TakeDamage(new Damage(20f)));
        }

        [Test]
        public void Died_IsRaisedOnce_AndClearsStatuses()
        {
            int deaths = 0;
            _combatant.Died += () => deaths++;
            _combatant.AddStatus(new StatusSpec("stun", tags: StatusTags.Stunned));

            _combatant.TakeDamage(new Damage(500f));
            _combatant.TakeDamage(new Damage(500f));

            Assert.AreEqual(1, deaths);
            Assert.IsFalse(_combatant.HasTag(StatusTags.Stunned));
        }

        [Test]
        public void Died_IsRaisedOnce_WhenListenerDealsKillingBlow()
        {
            int deaths = 0;
            _combatant.Died += () => deaths++;
            _combatant.Damaged += (_, lost) =>
            {
                if (lost > 0f) _combatant.TakeDamage(new Damage(500f));
            };

            _combatant.TakeDamage(new Damage(10f));

            Assert.AreEqual(1, deaths);
        }

        [Test]
        public void Dead_CannotBeHealedOrBuffed()
        {
            _combatant.TakeDamage(new Damage(100f));
            _combatant.Heal(50f);
            _combatant.AddStatus(new StatusSpec("buff"));

            Assert.IsTrue(_combatant.IsDead);
            Assert.AreEqual(0, _combatant.Statuses.Items.Count);
        }

        [Test]
        public void Resources_PayRegenerateAndClamp()
        {
            _combatant.Resources.Configure(ResourceType.Mana, 10f, 2f);
            var cost = new ResourceCost(ResourceType.Mana, 8f);

            Assert.IsTrue(_combatant.Resources.TryPay(cost));
            Assert.IsFalse(_combatant.Resources.TryPay(cost));
            Assert.AreEqual(2f, _combatant.Resources.GetCurrent(ResourceType.Mana));

            _combatant.Tick(3f);
            Assert.IsTrue(_combatant.Resources.CanPay(cost));

            _combatant.Tick(100f);
            Assert.AreEqual(10f, _combatant.Resources.GetCurrent(ResourceType.Mana));
        }
    }
}
