using System;
using Game.Core.Utils;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class TimerTests
    {
        private const float Tolerance = 1e-4f;

        [Test]
        public void Tick_NotStarted_DoesNothing()
        {
            var timer = new Timer(1f);

            Assert.That(timer.Tick(2f), Is.False);
            Assert.That(timer.Elapsed, Is.EqualTo(0f));
            Assert.That(timer.IsRunning, Is.False);
        }

        [Test]
        public void Tick_ReachesDuration_TrueOnlyOnCompletingFrame()
        {
            var timer = new Timer(1f);
            timer.Start();

            Assert.That(timer.Tick(0.25f), Is.False);
            Assert.That(timer.Tick(0.25f), Is.False);
            Assert.That(timer.Tick(0.25f), Is.False);
            Assert.That(timer.Tick(0.25f), Is.True);
            Assert.That(timer.Tick(0.25f), Is.False);
            Assert.That(timer.IsRunning, Is.False);
            Assert.That(timer.Progress01, Is.EqualTo(1f));
            Assert.That(timer.Remaining, Is.EqualTo(0f));
        }

        [Test]
        public void Tick_Overshoot_NonLoopClampsElapsed()
        {
            var timer = new Timer(1f);
            timer.Start();

            Assert.That(timer.Tick(1.5f), Is.True);
            Assert.That(timer.Elapsed, Is.EqualTo(1f));
        }

        [Test]
        public void Tick_Loop_KeepsRemainderAndKeepsRunning()
        {
            var timer = new Timer(1f, loop: true);
            timer.Start();

            Assert.That(timer.Tick(0.75f), Is.False);
            Assert.That(timer.Tick(0.5f), Is.True);
            Assert.That(timer.Elapsed, Is.EqualTo(0.25f).Within(Tolerance));
            Assert.That(timer.IsRunning, Is.True);
            Assert.That(timer.Tick(0.5f), Is.False);
            Assert.That(timer.Tick(0.25f), Is.True);
            Assert.That(timer.Elapsed, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void Tick_LoopOvershootManyCycles_ReturnsTrueOnceWithRemainder()
        {
            var timer = new Timer(1f, loop: true);
            timer.Start();

            Assert.That(timer.Tick(3.5f), Is.True);
            Assert.That(timer.Elapsed, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void Stop_WhileRunning_PausesAndKeepsElapsed()
        {
            var timer = new Timer(1f);
            timer.Start();
            timer.Tick(0.5f);

            timer.Stop();
            timer.Tick(0.25f);

            Assert.That(timer.Elapsed, Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(timer.Remaining, Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(timer.Progress01, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void Start_AfterCompletion_RestartsFromZero()
        {
            var timer = new Timer(1f);
            timer.Start();
            timer.Tick(1f);

            timer.Start();

            Assert.That(timer.IsRunning, Is.True);
            Assert.That(timer.Elapsed, Is.EqualTo(0f));
        }

        [Test]
        public void Reset_WhileRunning_ZeroesElapsedKeepsRunning()
        {
            var timer = new Timer(1f);
            timer.Start();
            timer.Tick(0.5f);

            timer.Reset();

            Assert.That(timer.Elapsed, Is.EqualTo(0f));
            Assert.That(timer.IsRunning, Is.True);
        }

        [Test]
        public void Duration_SetShorterThanElapsed_CompletesNextTick()
        {
            var timer = new Timer(2f);
            timer.Start();
            timer.Tick(1f);

            timer.Duration = 0.5f;

            Assert.That(timer.Tick(0.01f), Is.True);
        }

        [Test]
        public void Ctor_NegativeDuration_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Timer(-1f));
        }
    }
}
