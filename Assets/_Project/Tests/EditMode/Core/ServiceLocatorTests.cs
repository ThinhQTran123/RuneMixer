using System;
using Game.Core.Services;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class ServiceLocatorTests
    {
        private interface ITestService
        {
        }

        private sealed class TestService : ITestService
        {
        }

        [SetUp]
        public void SetUp() => ServiceLocator.Clear();

        [TearDown]
        public void TearDown() => ServiceLocator.Clear();

        [Test]
        public void Get_Registered_ReturnsSameInstance()
        {
            var service = new TestService();
            ServiceLocator.Register<ITestService>(service);

            Assert.That(ServiceLocator.Get<ITestService>(), Is.SameAs(service));
            Assert.That(ServiceLocator.IsRegistered<ITestService>(), Is.True);
        }

        [Test]
        public void Get_Missing_ThrowsInvalidOperationWithTypeName()
        {
            var exception = Assert.Throws<InvalidOperationException>(() => ServiceLocator.Get<ITestService>());

            Assert.That(exception.Message, Does.Contain(nameof(ITestService)));
        }

        [Test]
        public void Register_Duplicate_Throws()
        {
            ServiceLocator.Register<ITestService>(new TestService());

            Assert.Throws<InvalidOperationException>(() => ServiceLocator.Register<ITestService>(new TestService()));
        }

        [Test]
        public void TryGet_Missing_ReturnsFalseAndNull()
        {
            bool found = ServiceLocator.TryGet(out ITestService service);

            Assert.That(found, Is.False);
            Assert.That(service, Is.Null);
        }

        [Test]
        public void Unregister_Registered_RemovesService()
        {
            ServiceLocator.Register<ITestService>(new TestService());

            bool removed = ServiceLocator.Unregister<ITestService>();

            Assert.That(removed, Is.True);
            Assert.That(ServiceLocator.IsRegistered<ITestService>(), Is.False);
        }

        [Test]
        public void Clear_WithServices_RemovesAll()
        {
            ServiceLocator.Register<ITestService>(new TestService());

            ServiceLocator.Clear();

            Assert.That(ServiceLocator.Count, Is.EqualTo(0));
        }
    }
}
