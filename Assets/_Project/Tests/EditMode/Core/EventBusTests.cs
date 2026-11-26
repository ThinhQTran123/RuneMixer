using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Game.Core.Events;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.Core
{
    public sealed class EventBusTests
    {
        private struct TestEvent : IEvent
        {
            public int Value;
        }

        private struct OtherTestEvent : IEvent
        {
        }

        private readonly List<string> _calls = new List<string>();
        private int _lastValue;

        [SetUp]
        public void SetUp()
        {
            _calls.Clear();
            _lastValue = 0;
            EventBus<TestEvent>.Clear();
            EventBus<OtherTestEvent>.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            EventBus<TestEvent>.Clear();
            EventBus<OtherTestEvent>.Clear();
        }

        [Test]
        public void Raise_Subscribed_HandlerReceivesEvent()
        {
            EventBus<TestEvent>.Subscribe(HandlerA);

            EventBus<TestEvent>.Raise(new TestEvent { Value = 42 });

            Assert.That(_calls, Is.EqualTo(new[] { "A" }));
            Assert.That(_lastValue, Is.EqualTo(42));
        }

        [Test]
        public void Raise_AfterUnsubscribe_HandlerNotCalled()
        {
            EventBus<TestEvent>.Subscribe(HandlerA);
            bool removed = EventBus<TestEvent>.Unsubscribe(HandlerA);

            EventBus<TestEvent>.Raise(new TestEvent { Value = 1 });

            Assert.That(removed, Is.True);
            Assert.That(_calls, Is.Empty);
            Assert.That(EventBus<TestEvent>.HandlerCount, Is.EqualTo(0));
        }

        [Test]
        public void Subscribe_SameHandlerTwice_RegisteredOnce()
        {
            EventBus<TestEvent>.Subscribe(HandlerA);
            EventBus<TestEvent>.Subscribe(HandlerA);

            EventBus<TestEvent>.Raise(default);

            Assert.That(EventBus<TestEvent>.HandlerCount, Is.EqualTo(1));
            Assert.That(_calls.Count, Is.EqualTo(1));
        }

        [Test]
        public void Raise_MultipleHandlers_CalledInSubscriptionOrder()
        {
            EventBus<TestEvent>.Subscribe(HandlerA);
            EventBus<TestEvent>.Subscribe(HandlerB);

            EventBus<TestEvent>.Raise(default);

            Assert.That(_calls, Is.EqualTo(new[] { "A", "B" }));
        }

        [Test]
        public void Raise_HandlerUnsubscribesOtherDuringRaise_SnapshotStillCallsItThisTime()
        {
            EventBus<TestEvent>.Subscribe(HandlerUnsubscribesB);
            EventBus<TestEvent>.Subscribe(HandlerB);

            EventBus<TestEvent>.Raise(default);
            EventBus<TestEvent>.Raise(default);

            // Lần 1: snapshot vẫn gọi B; lần 2: B đã bị gỡ.
            Assert.That(_calls, Is.EqualTo(new[] { "U", "B", "U" }));
        }

        [Test]
        public void Raise_HandlerUnsubscribesItselfDuringRaise_NoExceptionAndRemoved()
        {
            EventBus<TestEvent>.Subscribe(HandlerSelfUnsubscribe);
            EventBus<TestEvent>.Subscribe(HandlerA);

            EventBus<TestEvent>.Raise(default);
            EventBus<TestEvent>.Raise(default);

            Assert.That(_calls, Is.EqualTo(new[] { "S", "A", "A" }));
            Assert.That(EventBus<TestEvent>.HandlerCount, Is.EqualTo(1));
        }

        [Test]
        public void Raise_HandlerSubscribesDuringRaise_NewHandlerCalledNextRaise()
        {
            EventBus<TestEvent>.Subscribe(HandlerSubscribesA);

            EventBus<TestEvent>.Raise(default);
            Assert.That(_calls, Is.EqualTo(new[] { "P" }));

            EventBus<TestEvent>.Raise(default);
            Assert.That(_calls, Is.EqualTo(new[] { "P", "P", "A" }));
        }

        [Test]
        public void Raise_HandlerThrows_LogsExceptionAndCallsOtherHandlers()
        {
            EventBus<TestEvent>.Subscribe(HandlerThrows);
            EventBus<TestEvent>.Subscribe(HandlerA);
            LogAssert.Expect(LogType.Exception, new Regex("boom from handler"));

            EventBus<TestEvent>.Raise(new TestEvent { Value = 7 });

            Assert.That(_calls, Is.EqualTo(new[] { "T", "A" }));
            Assert.That(_lastValue, Is.EqualTo(7));
        }

        [Test]
        public void Clear_WithHandlers_RemovesAll()
        {
            EventBus<TestEvent>.Subscribe(HandlerA);
            EventBus<TestEvent>.Subscribe(HandlerB);

            EventBus<TestEvent>.Clear();
            EventBus<TestEvent>.Raise(default);

            Assert.That(EventBus<TestEvent>.HandlerCount, Is.EqualTo(0));
            Assert.That(_calls, Is.Empty);
        }

        [Test]
        public void ClearAll_SeveralBuses_ClearsEveryBus()
        {
            EventBus<TestEvent>.Subscribe(HandlerA);
            EventBus<OtherTestEvent>.Subscribe(HandlerOther);

            EventBusRegistry.ClearAll();

            Assert.That(EventBus<TestEvent>.HandlerCount, Is.EqualTo(0));
            Assert.That(EventBus<OtherTestEvent>.HandlerCount, Is.EqualTo(0));
        }

        [Test]
        public void Subscribe_NullHandler_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => EventBus<TestEvent>.Subscribe(null));
        }

        private void HandlerA(in TestEvent evt)
        {
            _calls.Add("A");
            _lastValue = evt.Value;
        }

        private void HandlerB(in TestEvent evt) => _calls.Add("B");

        private void HandlerOther(in OtherTestEvent evt) => _calls.Add("O");

        private void HandlerThrows(in TestEvent evt)
        {
            _calls.Add("T");
            throw new InvalidOperationException("boom from handler");
        }

        private void HandlerUnsubscribesB(in TestEvent evt)
        {
            _calls.Add("U");
            EventBus<TestEvent>.Unsubscribe(HandlerB);
        }

        private void HandlerSelfUnsubscribe(in TestEvent evt)
        {
            _calls.Add("S");
            EventBus<TestEvent>.Unsubscribe(HandlerSelfUnsubscribe);
        }

        private void HandlerSubscribesA(in TestEvent evt)
        {
            _calls.Add("P");
            EventBus<TestEvent>.Subscribe(HandlerA);
        }
    }
}
