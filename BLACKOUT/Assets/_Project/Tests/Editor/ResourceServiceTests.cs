using System;
using NUnit.Framework;
using Blackout.Core;
using Blackout.Resources;

namespace Blackout.Tests
{
    [TestFixture]
    public class ResourceServiceTests
    {
        private IEventBus _eventBus;
        private ResourceService _service;
        private ResourceChangedEvent _capturedEvent;
        private bool _eventFired;

        [SetUp]
        public void SetUp()
        {
            _eventBus = new EventBus();
            _service = new ResourceService(_eventBus);
            _capturedEvent = new ResourceChangedEvent(ResourceType.Fuel, 0, 0, "init");
            _eventFired = false;
        }

        [TearDown]
        public void TearDown()
        {
            _eventBus?.Clear();
        }

        // Basic operations
        [Test]
        public void GetAmount_InitialState_ReturnsZero()
        {
            foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
            {
                if (type == ResourceType.Count) continue;
                Assert.That(_service.GetAmount(type), Is.EqualTo(0));
            }
        }

        [Test]
        public void CanAfford_ZeroAmount_ReturnsTrue()
        {
            foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
            {
                if (type == ResourceType.Count) continue;
                Assert.That(_service.CanAfford(type, 0), Is.True);
            }
        }

        [Test]
        public void CanAfford_NegativeAmount_ReturnsFalse()
        {
            foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
            {
                if (type == ResourceType.Count) continue;
                Assert.That(_service.CanAfford(type, -1), Is.False);
            }
        }

        // Add validation
        [Test]
        public void Add_PositiveAmount_UpdatesValueAndFiresEvent()
        {
            _service.OnChanged += OnEventFired;
            _service.Add(ResourceType.Fuel, 10, "test");

            Assert.That(_service.GetAmount(ResourceType.Fuel), Is.EqualTo(10));
            Assert.That(_eventFired, Is.True);
            Assert.That(_capturedEvent.OldAmount, Is.EqualTo(0));
            Assert.That(_capturedEvent.NewAmount, Is.EqualTo(10));
            Assert.That(_capturedEvent.Reason, Is.EqualTo("test"));
        }

        [Test]
        public void Add_ZeroAmount_NoStateChange_NoEvent()
        {
            _service.OnChanged += OnEventFired;
            _service.Add(ResourceType.Fuel, 0, "test");

            Assert.That(_service.GetAmount(ResourceType.Fuel), Is.EqualTo(0));
            Assert.That(_eventFired, Is.False);
        }

        [Test]
        public void Add_NegativeAmount_NoStateChange_NoEvent()
        {
            _service.Add(ResourceType.Fuel, -5, "test");

            Assert.That(_service.GetAmount(ResourceType.Fuel), Is.EqualTo(0));
            _service.OnChanged += OnEventFired;
            _eventFired = false;
            _service.Add(ResourceType.Fuel, -5, "test");
            Assert.That(_eventFired, Is.False);
        }

        [Test]
        public void Add_CappedAtCap_FiresEventWithActualNewAmount()
        {
            _service.SetCap(ResourceType.Fuel, 5);
            _service.OnChanged += OnEventFired;
            _service.Add(ResourceType.Fuel, 100, "test");

            Assert.That(_service.GetAmount(ResourceType.Fuel), Is.EqualTo(5));
            Assert.That(_capturedEvent.NewAmount, Is.EqualTo(5));
            Assert.That(_capturedEvent.OldAmount, Is.EqualTo(0));
            Assert.That(_eventFired, Is.True);
        }

        // F1: at-cap Add is a documented no-op — no state mutation, no event.
        [Test]
        public void Add_WhenAlreadyAtCap_NoStateChange_NoEventOnAnyChannel()
        {
            // Fill exactly to cap; the fill event fires before subscription.
            _service.SetCap(ResourceType.Fuel, 5);
            _service.Add(ResourceType.Fuel, 5, "fill");

            // Subscribe on BOTH documented channels (IResourceService.OnChanged):
            // an at-cap Add must raise nothing on either one.
            _service.OnChanged += OnEventFired;
            _eventBus.Subscribe<ResourceChangedEvent>(OnEventFromBus);
            _eventFired = false;

            _service.Add(ResourceType.Fuel, 10, "overflow");

            Assert.That(_service.GetAmount(ResourceType.Fuel), Is.EqualTo(5), "amount mutated by at-cap Add");
            Assert.That(_service.GetCap(ResourceType.Fuel), Is.EqualTo(5), "cap mutated by at-cap Add");
            Assert.That(_eventFired, Is.False, "event raised on some channel for a no-op at-cap Add");
        }

        // TrySpend validation
        [Test]
        public void TrySpend_InsufficientFunds_ReturnsFalse_NoEvent()
        {
            _service.Add(ResourceType.Fuel, 5);
            _service.OnChanged += OnEventFired;
            _eventFired = false;

            bool result = _service.TrySpend(ResourceType.Fuel, 10, "test");

            Assert.That(result, Is.False);
            Assert.That(_service.GetAmount(ResourceType.Fuel), Is.EqualTo(5));
            Assert.That(_eventFired, Is.False);
        }

        [Test]
        public void TrySpend_SufficientFunds_ReturnsTrue_FiresEvent()
        {
            _service.Add(ResourceType.Fuel, 10);
            _service.OnChanged += OnEventFired;
            _eventFired = false;

            bool result = _service.TrySpend(ResourceType.Fuel, 3, "test");

            Assert.That(result, Is.True);
            Assert.That(_service.GetAmount(ResourceType.Fuel), Is.EqualTo(7));
            Assert.That(_capturedEvent.OldAmount, Is.EqualTo(10));
            Assert.That(_capturedEvent.NewAmount, Is.EqualTo(7));
            Assert.That(_capturedEvent.Reason, Is.EqualTo("test"));
            Assert.That(_eventFired, Is.True);
        }

        [Test]
        public void TrySpend_ZeroAmount_ReturnsFalse_NoEvent()
        {
            _service.Add(ResourceType.Fuel, 10);
            _service.OnChanged += OnEventFired;
            _eventFired = false;

            bool result = _service.TrySpend(ResourceType.Fuel, 0, "test");

            Assert.That(result, Is.False);
            Assert.That(_service.GetAmount(ResourceType.Fuel), Is.EqualTo(10));
            Assert.That(_eventFired, Is.False);
        }

        [Test]
        public void TrySpend_NegativeAmount_ReturnsFalse_NoEvent()
        {
            _service.Add(ResourceType.Fuel, 10);
            _service.OnChanged += OnEventFired;
            _eventFired = false;

            bool result = _service.TrySpend(ResourceType.Fuel, -5, "test");

            Assert.That(result, Is.False);
            Assert.That(_service.GetAmount(ResourceType.Fuel), Is.EqualTo(10));
            Assert.That(_eventFired, Is.False);
        }

        // CanAfford verification
        [Test]
        public void CanAfford_ExactAmount_ReturnsTrue()
        {
            _service.Add(ResourceType.Fuel, 10);

            Assert.That(_service.CanAfford(ResourceType.Fuel, 10), Is.True);
        }

        [Test]
        public void CanAfford_OneLess_ReturnsTrue()
        {
            _service.Add(ResourceType.Fuel, 10);

            Assert.That(_service.CanAfford(ResourceType.Fuel, 9), Is.True);
        }

        [Test]
        public void CanAfford_OneMore_ReturnsFalse()
        {
            _service.Add(ResourceType.Fuel, 10);

            Assert.That(_service.CanAfford(ResourceType.Fuel, 11), Is.False);
        }

        // Cap management
        [Test]
        public void SetCap_LowerThanCurrent_TruncatesAndFiresEvent()
        {
            _service.Add(ResourceType.Fuel, 100);
            _service.OnChanged += OnEventFired;
            _eventFired = false;

            _service.SetCap(ResourceType.Fuel, 50);

            Assert.That(_service.GetAmount(ResourceType.Fuel), Is.EqualTo(50));
            Assert.That(_service.GetCap(ResourceType.Fuel), Is.EqualTo(50));
            Assert.That(_eventFired, Is.True);
        }

        [Test]
        public void SetCap_Negative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _service.SetCap(ResourceType.Fuel, -1));
        }

        [Test]
        public void GetCap_DefaultCap_ReturnsIntMaxValue()
        {
            foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
            {
                if (type == ResourceType.Count) continue;
                Assert.That(_service.GetCap(type), Is.EqualTo(int.MaxValue));
            }
        }

        // Event bus integration
        [Test]
        public void Event_PublishedToEventBus_WhenAddOccurs()
        {
            _eventBus.Subscribe<ResourceChangedEvent>(OnEventFromBus);
            _eventFired = false;

            _service.Add(ResourceType.Fuel, 10, "test");

            Assert.That(_eventFired, Is.True);
            Assert.That(_capturedEvent.ResourceType, Is.EqualTo(ResourceType.Fuel));
        }

        [Test]
        public void Event_PublishedToEventBus_WhenSpendOccurs()
        {
            _service.Add(ResourceType.Fuel, 10);
            _eventBus.Subscribe<ResourceChangedEvent>(OnEventFromBus);
            _eventFired = false;

            _service.TrySpend(ResourceType.Fuel, 3, "test");

            Assert.That(_eventFired, Is.True);
            Assert.That(_capturedEvent.NewAmount, Is.EqualTo(7));
        }

        // Event struct verification
        [Test]
        public void ResourceChangedEvent_IsReadonlyStruct()
        {
            var evt = new ResourceChangedEvent(ResourceType.Fuel, 0, 10, "test");

            Assert.That(evt.ResourceType, Is.EqualTo(ResourceType.Fuel));
            Assert.That(evt.OldAmount, Is.EqualTo(0));
            Assert.That(evt.NewAmount, Is.EqualTo(10));
            Assert.That(evt.Reason, Is.EqualTo("test"));
        }

        [Test]
        public void ResourceChangedEvent_Equals_ReturnsTrueForSameValues()
        {
            var evt1 = new ResourceChangedEvent(ResourceType.Fuel, 0, 10, "test");
            var evt2 = new ResourceChangedEvent(ResourceType.Fuel, 0, 10, "test");

            Assert.That(evt1.Equals(evt2), Is.True);
            Assert.That(evt1 == evt2, Is.True);
        }

        [Test]
        public void ResourceChangedEvent_GetHashCode_Consistent()
        {
            var evt = new ResourceChangedEvent(ResourceType.Fuel, 0, 10, "test");
            int hash1 = evt.GetHashCode();
            int hash2 = evt.GetHashCode();

            Assert.That(hash1, Is.EqualTo(hash2));
        }

        // Private helper
        private void OnEventFired(ResourceChangedEvent evt)
        {
            _capturedEvent = evt;
            _eventFired = true;
        }

        private void OnEventFromBus(ResourceChangedEvent evt)
        {
            _capturedEvent = evt;
            _eventFired = true;
        }
    }
}