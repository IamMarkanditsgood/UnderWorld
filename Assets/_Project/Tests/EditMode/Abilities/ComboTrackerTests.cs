using NUnit.Framework;
using UnderWorld.Core.Abilities;
using UnderWorld.Core.Combat;

namespace UnderWorld.Tests.Abilities
{
    public sealed class ComboTrackerTests
    {
        private AbilitySet _set;
        private ComboTracker _combo;
        private Ability _first;
        private Ability _second;
        private Ability _blink;

        [SetUp]
        public void SetUp()
        {
            _set = new AbilitySet(new Combatant(Team.Player, 100f));
            _combo = new ComboTracker(_set);
            _first = Grant(new AbilitySpec("slash 1", active: 0.1f, recovery: 0.4f));
            _second = Grant(new AbilitySpec("slash 2", active: 0.1f, recovery: 0.4f));
            _blink = Grant(new AbilitySpec("blink"));
            _combo.Add(new ComboStep(_first, _first, _second, 0.6f));
        }

        [Test]
        public void SameRequestInWindow_GivesNextStep_AndCutsRecovery()
        {
            _set.TryActivate(_first);
            Assert.IsFalse(_combo.TryResolve(_first, out _));

            Tick(0.2f);
            Assert.IsTrue(_combo.TryResolve(_first, out Ability next));
            Assert.AreSame(_second, next);
            Assert.AreEqual(ActivationResult.Success, _set.TryActivate(next, interruptsRecovery: true));
            Assert.AreSame(_second, _set.Current);
        }

        [Test]
        public void RemovedStep_NoLongerContinuesTheSeries()
        {
            var step = new ComboStep(_first, _blink, _second, 0.6f);
            _combo.Add(step);
            _set.TryActivate(_first);
            Tick(0.2f);
            Assert.IsTrue(_combo.TryResolve(_blink, out _));

            _combo.Remove(step);

            Assert.IsFalse(_combo.TryResolve(_blink, out _));
            Assert.IsTrue(_combo.TryResolve(_first, out _));
        }

        [Test]
        public void WindowPassed_SeriesStartsOver()
        {
            _set.TryActivate(_first);
            Tick(0.1f);
            Tick(0.7f);

            Assert.IsFalse(_combo.TryResolve(_first, out _));
        }

        [Test]
        public void InstantAbility_KeepsTheSeries()
        {
            _set.TryActivate(_first);
            Tick(0.2f);
            _set.TryActivate(_blink);

            Assert.IsTrue(_combo.TryResolve(_first, out _));
        }

        [Test]
        public void Cancel_BreaksTheSeries()
        {
            _set.TryActivate(_first);
            Tick(0.2f);
            _set.Cancel();

            Assert.IsFalse(_combo.TryResolve(_first, out _));
        }

        private void Tick(float deltaTime)
        {
            _combo.Tick(deltaTime);
            _set.Tick(deltaTime);
        }

        private Ability Grant(AbilitySpec spec)
        {
            var ability = new Ability(spec);
            _set.Grant(ability);
            return ability;
        }
    }
}
