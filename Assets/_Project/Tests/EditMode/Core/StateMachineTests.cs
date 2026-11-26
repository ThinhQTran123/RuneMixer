using System;
using System.Collections.Generic;
using Game.Core.StateMachine;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class StateMachineTests
    {
        private enum TestState
        {
            Idle,
            Walk,
            Attack
        }

        private sealed class RecordingState : IState
        {
            private readonly string _name;
            private readonly List<string> _log;

            public RecordingState(string name, List<string> log)
            {
                _name = name;
                _log = log;
            }

            public float TickedTime { get; private set; }

            public Action OnEnter { get; set; }

            public void Enter()
            {
                _log.Add(_name + ".Enter");
                OnEnter?.Invoke();
            }

            public void Exit() => _log.Add(_name + ".Exit");

            public void Tick(float deltaTime) => TickedTime += deltaTime;
        }

        private List<string> _log;
        private StateMachine<TestState> _machine;
        private RecordingState _idle;
        private RecordingState _walk;

        [SetUp]
        public void SetUp()
        {
            _log = new List<string>();
            _machine = new StateMachine<TestState>();
            _idle = new RecordingState("Idle", _log);
            _walk = new RecordingState("Walk", _log);
            _machine.Register(TestState.Idle, _idle);
            _machine.Register(TestState.Walk, _walk);
        }

        [Test]
        public void ChangeState_First_EntersWithoutExit()
        {
            bool changed = _machine.ChangeState(TestState.Idle);

            Assert.That(changed, Is.True);
            Assert.That(_log, Is.EqualTo(new[] { "Idle.Enter" }));
            Assert.That(_machine.CurrentKey, Is.EqualTo(TestState.Idle));
            Assert.That(_machine.CurrentState, Is.SameAs(_idle));
            Assert.That(_machine.HasPreviousState, Is.False);
        }

        [Test]
        public void ChangeState_ToOther_ExitsOldBeforeEnteringNew()
        {
            _machine.ChangeState(TestState.Idle);

            _machine.ChangeState(TestState.Walk);

            Assert.That(_log, Is.EqualTo(new[] { "Idle.Enter", "Idle.Exit", "Walk.Enter" }));
            Assert.That(_machine.CurrentKey, Is.EqualTo(TestState.Walk));
            Assert.That(_machine.PreviousKey, Is.EqualTo(TestState.Idle));
        }

        [Test]
        public void ChangeState_SameAsCurrent_ReturnsFalseAndDoesNotReEnter()
        {
            _machine.ChangeState(TestState.Idle);
            int raised = 0;
            _machine.StateChanged += (_, _) => raised++;

            bool changed = _machine.ChangeState(TestState.Idle);

            Assert.That(changed, Is.False);
            Assert.That(_log, Is.EqualTo(new[] { "Idle.Enter" }));
            Assert.That(raised, Is.EqualTo(0));
        }

        [Test]
        public void StateChanged_Transition_RaisedAfterExitAndEnterWithPreviousAndNext()
        {
            _machine.ChangeState(TestState.Idle);
            TestState previous = TestState.Attack;
            TestState next = TestState.Attack;
            int logCountAtRaise = -1;
            _machine.StateChanged += (p, n) =>
            {
                previous = p;
                next = n;
                logCountAtRaise = _log.Count;
            };

            _machine.ChangeState(TestState.Walk);

            Assert.That(previous, Is.EqualTo(TestState.Idle));
            Assert.That(next, Is.EqualTo(TestState.Walk));
            Assert.That(logCountAtRaise, Is.EqualTo(3)); // Idle.Enter, Idle.Exit, Walk.Enter đã chạy
        }

        [Test]
        public void ChangeState_UnregisteredKey_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => _machine.ChangeState(TestState.Attack));
        }

        [Test]
        public void ChangeState_CalledInsideEnter_Throws()
        {
            _walk.OnEnter = () => _machine.ChangeState(TestState.Idle);
            _machine.ChangeState(TestState.Idle);

            Assert.Throws<InvalidOperationException>(() => _machine.ChangeState(TestState.Walk));
        }

        [Test]
        public void Register_DuplicateKey_Throws()
        {
            Assert.Throws<ArgumentException>(() => _machine.Register(TestState.Idle, _walk));
        }

        [Test]
        public void HasState_RegisteredAndUnregistered_ReturnsCorrectly()
        {
            Assert.That(_machine.HasState(TestState.Walk), Is.True);
            Assert.That(_machine.HasState(TestState.Attack), Is.False);
        }

        [Test]
        public void Tick_CurrentState_ForwardsDeltaTimeOnlyToCurrent()
        {
            _machine.ChangeState(TestState.Walk);

            _machine.Tick(0.5f);
            _machine.Tick(0.25f);

            Assert.That(_walk.TickedTime, Is.EqualTo(0.75f).Within(1e-4f));
            Assert.That(_idle.TickedTime, Is.EqualTo(0f));
        }

        [Test]
        public void Tick_NoState_DoesNothing()
        {
            Assert.DoesNotThrow(() => _machine.Tick(1f));
        }
    }
}
