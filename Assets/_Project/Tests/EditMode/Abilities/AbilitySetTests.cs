using System.Collections.Generic;
using NUnit.Framework;
using UnderWorld.Core.Abilities;
using UnderWorld.Core.Combat;

namespace UnderWorld.Tests.Abilities
{
    public sealed class AbilitySetTests
    {
        private static readonly ResourceCost ManaCost = new ResourceCost(ResourceType.Mana, 6f);
        private static readonly StatusSpec Stun = new StatusSpec("stun", duration: 1f, tags: StatusTags.Stunned);

        private Combatant _owner;
        private AbilitySet _set;
        private List<string> _log;

        [SetUp]
        public void SetUp()
        {
            _owner = new Combatant(Team.Player, 100f);
            _owner.Resources.Configure(ResourceType.Mana, 10f, 0f);
            _owner.Stats.SetBase(StatType.MoveSpeed, 4f);
            _set = new AbilitySet(_owner);
            _log = new List<string>();
            _set.Started += a => _log.Add("started");
            _set.Activated += a => _log.Add("activated");
            _set.Deactivated += a => _log.Add("deactivated");
            _set.Finished += a => _log.Add("finished");
            _set.Cancelled += a => _log.Add("cancelled");
        }

        [Test]
        public void Phases_RunInOrder()
        {
            Ability slash = Grant(new AbilitySpec("slash", windup: 0.5f, active: 0.25f, recovery: 0.25f));

            Assert.AreEqual(ActivationResult.Success, _set.TryActivate(slash));
            Assert.AreEqual(AbilityPhase.Windup, slash.Phase);
            _set.Tick(0.5f);
            Assert.AreEqual(AbilityPhase.Active, slash.Phase);
            _set.Tick(0.25f);
            Assert.AreEqual(AbilityPhase.Recovery, slash.Phase);
            _set.Tick(0.25f);

            Assert.IsNull(_set.Current);
            CollectionAssert.AreEqual(new[] { "started", "activated", "deactivated", "finished" }, _log);
        }

        [Test]
        public void LongFrame_RunsAllPhasesOnce()
        {
            Ability slash = Grant(new AbilitySpec("slash", windup: 0.5f, active: 0.25f, recovery: 0.25f));
            _set.TryActivate(slash);

            _set.Tick(5f);

            CollectionAssert.AreEqual(new[] { "started", "activated", "deactivated", "finished" }, _log);
        }

        [Test]
        public void NoWindup_ActivatesInSameCall()
        {
            Ability slash = Grant(new AbilitySpec("slash", active: 0.2f));

            _set.TryActivate(slash);

            Assert.AreEqual(AbilityPhase.Active, slash.Phase);
        }

        [Test]
        public void Cost_IsPaidOnActivation_NotOnStart()
        {
            Ability fireball = Grant(new AbilitySpec("fireball", cost: ManaCost, cooldown: 2f, windup: 1f));

            _set.TryActivate(fireball);
            Assert.AreEqual(10f, _owner.Resources.GetCurrent(ResourceType.Mana));
            Assert.AreEqual(0f, fireball.CooldownLeft);

            _set.Tick(1f);
            Assert.AreEqual(4f, _owner.Resources.GetCurrent(ResourceType.Mana));
            Assert.AreEqual(2f, fireball.CooldownLeft);
        }

        [Test]
        public void ManaLostDuringWindup_CancelsWithoutActivation()
        {
            Ability fireball = Grant(new AbilitySpec("fireball", cost: ManaCost, windup: 1f));
            _set.TryActivate(fireball);
            _owner.Resources.TryPay(ManaCost);

            _set.Tick(1f);

            CollectionAssert.AreEqual(new[] { "started", "cancelled" }, _log);
        }

        [Test]
        public void Refusals_ExplainTheReason()
        {
            Ability slash = Grant(new AbilitySpec("slash", windup: 1f));
            Ability fireball = Grant(new AbilitySpec("fireball", cost: ManaCost, cooldown: 1f));
            var unknown = new Ability(new AbilitySpec("unknown"));

            Assert.AreEqual(ActivationResult.NotGranted, _set.TryActivate(unknown));
            Assert.AreEqual(ActivationResult.Success, _set.TryActivate(fireball));
            Assert.AreEqual(ActivationResult.OnCooldown, _set.TryActivate(fireball));
            _set.Tick(1f);
            Assert.AreEqual(ActivationResult.NotEnoughResource, _set.TryActivate(fireball));

            _set.TryActivate(slash);
            Assert.AreEqual(ActivationResult.Busy, _set.TryActivate(slash));
            _owner.AddStatus(Stun);
            Assert.AreEqual(ActivationResult.Stunned, _set.TryActivate(slash));
            _owner.TakeDamage(new Damage(100f));
            Assert.AreEqual(ActivationResult.Dead, _set.TryActivate(slash));
        }

        [Test]
        public void Stun_CancelsCurrent_AndRestoresSpeed()
        {
            Ability slash = Grant(new AbilitySpec("slash", active: 1f, moveSpeed: 0.5f));
            _set.TryActivate(slash);
            Assert.AreEqual(2f, _owner.Stats.Get(StatType.MoveSpeed));

            _owner.AddStatus(Stun);
            _set.Tick(0.1f);

            Assert.IsNull(_set.Current);
            Assert.AreEqual(4f, _owner.Stats.Get(StatType.MoveSpeed));
            CollectionAssert.AreEqual(new[] { "started", "activated", "deactivated", "cancelled" }, _log);
        }

        [Test]
        public void Hold_StaysActive_UntilReleased()
        {
            Ability block = Grant(new AbilitySpec("block", ActivationMode.Hold, recovery: 0.2f));
            _set.TryActivate(block);
            _set.Tick(10f);
            Assert.AreEqual(AbilityPhase.Active, block.Phase);

            _set.Release(block);
            _set.Tick(0.1f);
            Assert.AreEqual(AbilityPhase.Recovery, block.Phase);
            _set.Tick(0.2f);
            Assert.IsNull(_set.Current);
        }

        [Test]
        public void Instant_WorksDuringAnotherAbility()
        {
            Ability slash = Grant(new AbilitySpec("slash", windup: 1f));
            Ability blink = Grant(new AbilitySpec("blink", cooldown: 3f));
            _set.TryActivate(slash);

            Assert.AreEqual(ActivationResult.Success, _set.TryActivate(blink));
            Assert.AreSame(slash, _set.Current);
            Assert.AreEqual(3f, blink.CooldownLeft);
        }

        [Test]
        public void CancelFromListener_IsSafe()
        {
            Ability slash = Grant(new AbilitySpec("slash", active: 0.1f, recovery: 0.1f));
            _set.Activated += a => _set.Cancel();

            _set.TryActivate(slash);
            _set.Tick(1f);

            Assert.IsNull(_set.Current);
            Assert.AreEqual(1, _log.FindAll(entry => entry == "cancelled").Count);
        }

        [Test]
        public void Revoke_CancelsCurrent_AndForbidsNextUse()
        {
            Ability slash = Grant(new AbilitySpec("slash", active: 1f, moveSpeed: 0.5f));
            _set.TryActivate(slash);

            Assert.IsTrue(_set.Revoke(slash));

            Assert.IsNull(_set.Current);
            Assert.AreEqual(4f, _owner.Stats.Get(StatType.MoveSpeed));
            Assert.AreEqual(ActivationResult.NotGranted, _set.TryActivate(slash));
        }

        private Ability Grant(AbilitySpec spec)
        {
            var ability = new Ability(spec);
            _set.Grant(ability);
            return ability;
        }
    }
}
