using Game.Core.Stats;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class StatTests
    {
        private const float Tolerance = 1e-4f;

        [Test]
        public void Value_NoModifiers_EqualsBase()
        {
            var stat = new Stat(10f);

            Assert.That(stat.Value, Is.EqualTo(10f).Within(Tolerance));
        }

        [Test]
        public void Value_FlatThenPercentAddThenPercentMult_AppliesInOrder()
        {
            var stat = new Stat(10f);
            // Thêm ngược thứ tự để chắc công thức không phụ thuộc thứ tự thêm.
            stat.AddModifier(new StatModifier(0.5f, StatModType.PercentMult));
            stat.AddModifier(new StatModifier(0.2f, StatModType.PercentAdd));
            stat.AddModifier(new StatModifier(5f, StatModType.Flat));

            // (10 + 5) × (1 + 0.2) × (1 + 0.5) = 27
            Assert.That(stat.Value, Is.EqualTo(27f).Within(Tolerance));
        }

        [Test]
        public void Value_MultiplePercentAdd_SumsBeforeMultiplying()
        {
            var stat = new Stat(100f);
            stat.AddModifier(new StatModifier(0.1f, StatModType.PercentAdd));
            stat.AddModifier(new StatModifier(0.1f, StatModType.PercentAdd));

            Assert.That(stat.Value, Is.EqualTo(120f).Within(Tolerance));
        }

        [Test]
        public void Value_MultiplePercentMult_Compounds()
        {
            var stat = new Stat(100f);
            stat.AddModifier(new StatModifier(0.1f, StatModType.PercentMult));
            stat.AddModifier(new StatModifier(0.1f, StatModType.PercentMult));

            Assert.That(stat.Value, Is.EqualTo(121f).Within(Tolerance));
        }

        [Test]
        public void Value_AfterBaseValueChanged_Recalculates()
        {
            var stat = new Stat(10f);
            stat.AddModifier(new StatModifier(1f, StatModType.PercentAdd));
            Assert.That(stat.Value, Is.EqualTo(20f).Within(Tolerance));

            stat.BaseValue = 20f;

            Assert.That(stat.Value, Is.EqualTo(40f).Within(Tolerance));
        }

        [Test]
        public void Value_AfterModifierAdded_Recalculates()
        {
            var stat = new Stat(10f);
            Assert.That(stat.Value, Is.EqualTo(10f).Within(Tolerance));

            stat.AddModifier(new StatModifier(2f, StatModType.Flat));

            Assert.That(stat.Value, Is.EqualTo(12f).Within(Tolerance));
        }

        [Test]
        public void RemoveModifier_Existing_ReturnsTrueAndRestoresValue()
        {
            var stat = new Stat(10f);
            var modifier = new StatModifier(5f, StatModType.Flat);
            stat.AddModifier(modifier);

            bool removed = stat.RemoveModifier(modifier);

            Assert.That(removed, Is.True);
            Assert.That(stat.Value, Is.EqualTo(10f).Within(Tolerance));
        }

        [Test]
        public void RemoveModifier_Missing_ReturnsFalse()
        {
            var stat = new Stat(10f);
            stat.AddModifier(new StatModifier(5f, StatModType.Flat, new object()));

            bool removed = stat.RemoveModifier(new StatModifier(5f, StatModType.Flat, new object()));

            Assert.That(removed, Is.False);
            Assert.That(stat.Modifiers.Count, Is.EqualTo(1));
        }

        [Test]
        public void RemoveAllFromSource_MixedSources_RemovesOnlyMatchingAndReturnsCount()
        {
            var relic = new object();
            var buff = new object();
            var stat = new Stat(10f);
            stat.AddModifier(new StatModifier(5f, StatModType.Flat, relic));
            stat.AddModifier(new StatModifier(0.5f, StatModType.PercentAdd, relic));
            stat.AddModifier(new StatModifier(2f, StatModType.Flat, buff));

            int removed = stat.RemoveAllFromSource(relic);

            Assert.That(removed, Is.EqualTo(2));
            Assert.That(stat.Modifiers.Count, Is.EqualTo(1));
            Assert.That(stat.Value, Is.EqualTo(12f).Within(Tolerance));
        }

        [Test]
        public void RemoveAllFromSource_UnknownSource_ReturnsZero()
        {
            var stat = new Stat(10f);
            stat.AddModifier(new StatModifier(5f, StatModType.Flat, new object()));

            Assert.That(stat.RemoveAllFromSource(new object()), Is.EqualTo(0));
            Assert.That(stat.Value, Is.EqualTo(15f).Within(Tolerance));
        }

        [Test]
        public void ClearModifiers_WithModifiers_RestoresBase()
        {
            var stat = new Stat(10f);
            stat.AddModifier(new StatModifier(5f, StatModType.Flat));
            stat.AddModifier(new StatModifier(1f, StatModType.PercentMult));

            stat.ClearModifiers();

            Assert.That(stat.Modifiers.Count, Is.EqualTo(0));
            Assert.That(stat.Value, Is.EqualTo(10f).Within(Tolerance));
        }

        [Test]
        public void ValueChanged_ModifierAdded_RaisedOnceWithNewValue()
        {
            var stat = new Stat(10f);
            int raised = 0;
            float observed = 0f;
            stat.ValueChanged += s =>
            {
                raised++;
                observed = s.Value;
            };

            stat.AddModifier(new StatModifier(5f, StatModType.Flat));

            Assert.That(raised, Is.EqualTo(1));
            Assert.That(observed, Is.EqualTo(15f).Within(Tolerance));
        }

        [Test]
        public void ValueChanged_FinalValueUnchanged_NotRaised()
        {
            var stat = new Stat(10f);
            int raised = 0;
            stat.ValueChanged += _ => raised++;

            // Flat 0 và PercentMult 0 không đổi giá trị cuối.
            stat.AddModifier(new StatModifier(0f, StatModType.Flat));
            stat.AddModifier(new StatModifier(0f, StatModType.PercentMult));
            stat.BaseValue = 10f;

            Assert.That(raised, Is.EqualTo(0));
        }

        [Test]
        public void ValueChanged_BaseValueChanged_Raised()
        {
            var stat = new Stat(10f);
            int raised = 0;
            stat.ValueChanged += _ => raised++;

            stat.BaseValue = 11f;
            stat.RemoveAllFromSource(new object());

            Assert.That(raised, Is.EqualTo(1));
        }

        [Test]
        public void ValueChanged_SubscribedAfterLazyChanges_ComparesAgainstCurrentValue()
        {
            var stat = new Stat(10f);
            stat.AddModifier(new StatModifier(5f, StatModType.Flat)); // không subscriber → chỉ dirty
            int raised = 0;
            stat.ValueChanged += _ => raised++;

            stat.AddModifier(new StatModifier(0f, StatModType.Flat));

            Assert.That(raised, Is.EqualTo(0));
            Assert.That(stat.Value, Is.EqualTo(15f).Within(Tolerance));
        }
    }
}
