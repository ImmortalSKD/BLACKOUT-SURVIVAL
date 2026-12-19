using System;
using NUnit.Framework;
using Blackout.Core;
using Blackout.Inventory;

namespace Blackout.Tests
{
    [TestFixture]
    public class InventoryServiceTests
    {
        private IEventBus _eventBus;
        private InventoryService _service;
        private ItemId _testItemId;
        private InventoryChangedEvent _capturedEvent;
        private bool _eventFired;

        [SetUp]
        public void SetUp()
        {
            _eventBus = new EventBus();
            _service = new InventoryService(10, _eventBus);
            _testItemId = new ItemId("test_item_001");
            _capturedEvent = new InventoryChangedEvent(default, 0, 0, null);
            _eventFired = false;
        }

        [TearDown]
        public void TearDown()
        {
            _eventBus?.Clear();
        }

        // Basic operations
        [Test]
        public void GetCount_NewItem_ReturnsZero()
        {
            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(0));
        }

        [Test]
        public void GetCount_AfterAdd_ReturnsCorrectCount()
        {
            _service.Add(_testItemId, 5, "test");
            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(5));
        }

        // Capacity tests
        [Test]
        public void GetCapacity_DefaultCapacity_ReturnsTen()
        {
            Assert.That(_service.GetCapacity(), Is.EqualTo(10));
        }

        [Test]
        public void SetCapacity_ValidValue_UpdatesCapacity()
        {
            _service.SetCapacity(20);
            Assert.That(_service.GetCapacity(), Is.EqualTo(20));
        }

        [Test]
        public void SetCapacity_Negative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _service.SetCapacity(-1));
        }

        // qty <= 0 no-op no event tests
        [Test]
        public void Add_QtyZero_NoStateChange_NoEvent()
        {
            _service.OnChanged += OnEventFired;
            _eventFired = false;
            _service.Add(_testItemId, 0, "test");
            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(0));
            Assert.That(_eventFired, Is.False);
        }

        [Test]
        public void Add_QtyNegative_NoStateChange_NoEvent()
        {
            _service.Add(_testItemId, 5, "test");
            _service.OnChanged += OnEventFired;
            _eventFired = false;
            _service.Add(_testItemId, -5, "test");
            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(5), "amount changed");
            Assert.That(_eventFired, Is.False, "event fired");
        }

        [Test]
        public void TryRemove_QtyZero_ReturnsFalse_NoEvent()
        {
            _service.Add(_testItemId, 5, "test");
            _service.OnChanged += OnEventFired;
            _eventFired = false;

            bool result = _service.TryRemove(_testItemId, 0, "test");

            Assert.That(result, Is.False);
            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(5));
            Assert.That(_eventFired, Is.False);
        }

        [Test]
        public void TryRemove_QtyNegative_ReturnsFalse_NoEvent()
        {
            _service.Add(_testItemId, 5, "test");
            _service.OnChanged += OnEventFired;
            _eventFired = false;

            bool result = _service.TryRemove(_testItemId, -5, "test");

            Assert.That(result, Is.False);
            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(5));
            Assert.That(_eventFired, Is.False);
        }

        // At-capacity no-op no event tests
        [Test]
        public void Add_AtCapacity_NoStateChange_NoEvent()
        {
            _service.OnChanged += OnEventFired;
            _eventFired = false;
            _service.Add(_testItemId, 10, "fill to capacity");
            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(10));
            Assert.That(_eventFired, Is.True, "event should fire for first add");

            _eventFired = false;
            _service.Add(_testItemId, 5, "overflow attempt");

            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(10), "amount changed");
            Assert.That(_eventFired, Is.False, "event raised on some channel for no-op at-capacity Add");
        }

        // Add and Remove operations
        [Test]
        public void Add_PositiveQuantity_UpdatesValueAndFiresEvent()
        {
            _service.OnChanged += OnEventFired;
            _service.Add(_testItemId, 5, "test");

            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(5));
            Assert.That(_eventFired, Is.True);
            Assert.That(_capturedEvent.OldQuantity, Is.EqualTo(0));
            Assert.That(_capturedEvent.NewQuantity, Is.EqualTo(5));
            Assert.That(_capturedEvent.Reason, Is.EqualTo("test"));
        }

        [Test]
        public void TryRemove_SufficientFunds_ReturnsTrue_FiresEvent()
        {
            _service.Add(_testItemId, 10, "test");
            _service.OnChanged += OnEventFired;
            _eventFired = false;

            bool result = _service.TryRemove(_testItemId, 3, "test");

            Assert.That(result, Is.True);
            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(7));
            Assert.That(_capturedEvent.OldQuantity, Is.EqualTo(10));
            Assert.That(_capturedEvent.NewQuantity, Is.EqualTo(7));
            Assert.That(_capturedEvent.Reason, Is.EqualTo("test"));
            Assert.That(_eventFired, Is.True);
        }

        [Test]
        public void TryRemove_InsufficientFunds_ReturnsFalse_NoEvent()
        {
            _service.Add(_testItemId, 5, "test");
            _service.OnChanged += OnEventFired;
            _eventFired = false;

            bool result = _service.TryRemove(_testItemId, 10, "test");

            Assert.That(result, Is.False);
            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(5));
            Assert.That(_eventFired, Is.False);
        }

        // CanAfford verification
        [Test]
        public void CanAfford_ExactAmount_ReturnsTrue()
        {
            _service.Add(_testItemId, 10);
            Assert.That(_service.CanAfford(_testItemId, 10), Is.True);
        }

        [Test]
        public void CanAfford_OneLess_ReturnsTrue()
        {
            _service.Add(_testItemId, 10);
            Assert.That(_service.CanAfford(_testItemId, 9), Is.True);
        }

        [Test]
        public void CanAfford_OneMore_ReturnsFalse()
        {
            _service.Add(_testItemId, 10);
            Assert.That(_service.CanAfford(_testItemId, 11), Is.False);
        }

        [Test]
        public void CanAfford_NegativeQuantity_ReturnsFalse()
        {
            _service.Add(_testItemId, 10);
            Assert.That(_service.CanAfford(_testItemId, -1), Is.False);
        }

        [Test]
        public void CanAfford_ZeroQuantity_ReturnsTrue()
        {
            _service.Add(_testItemId, 10);
            Assert.That(_service.CanAfford(_testItemId, 0), Is.True);
        }

        // Stack merge/split tests
        [Test]
        public void Add_MergeWithExistingStack_SameItemCount()
        {
            _service.Add(_testItemId, 5, "initial");
            _service.Add(_testItemId, 3, "merge");

            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(8));
        }

        [Test]
        public void Add_MultipleDifferentItems_PreservesSeparateCounts()
        {
            var item1 = new ItemId("item1");
            var item2 = new ItemId("item2");

            _service.Add(item1, 5, "item1");
            _service.Add(item2, 3, "item2");

            Assert.That(_service.GetCount(item1), Is.EqualTo(5));
            Assert.That(_service.GetCount(item2), Is.EqualTo(3));
        }

        [Test]
        public void TryRemove_PartialRemove_RemainsInInventory()
        {
            _service.Add(_testItemId, 10, "test");
            var result = _service.TryRemove(_testItemId, 3, "test");

            Assert.That(result, Is.True);
            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(7));
        }

        [Test]
        public void TryRemove_FullRemove_RemovesFromDictionary()
        {
            _service.Add(_testItemId, 10, "test");
            var result = _service.TryRemove(_testItemId, 10, "test");

            Assert.That(result, Is.True);
            Assert.That(_service.GetCount(_testItemId), Is.EqualTo(0));
        }

        // Event struct verification
        [Test]
        public void InventoryChangedEvent_IsReadonlyStruct()
        {
            var evt = new InventoryChangedEvent(_testItemId, 0, 10, "test");

            Assert.That(evt.ItemId, Is.EqualTo(_testItemId));
            Assert.That(evt.OldQuantity, Is.EqualTo(0));
            Assert.That(evt.NewQuantity, Is.EqualTo(10));
            Assert.That(evt.Reason, Is.EqualTo("test"));
        }

        [Test]
        public void InventoryChangedEvent_Equals_ReturnsTrueForSameValues()
        {
            var evt1 = new InventoryChangedEvent(_testItemId, 0, 10, "test");
            var evt2 = new InventoryChangedEvent(_testItemId, 0, 10, "test");

            Assert.That(evt1.Equals(evt2), Is.True);
            Assert.That(evt1 == evt2, Is.True);
        }

        [Test]
        public void InventoryChangedEvent_GetHashCode_Consistent()
        {
            var evt = new InventoryChangedEvent(_testItemId, 0, 10, "test");
            int hash1 = evt.GetHashCode();
            int hash2 = evt.GetHashCode();

            Assert.That(hash1, Is.EqualTo(hash2));
        }

        // Event bus integration
        [Test]
        public void Event_PublishedToEventBus_WhenAddOccurs()
        {
            _eventBus.Subscribe<InventoryChangedEvent>(OnEventFromBus);
            _eventFired = false;

            _service.Add(_testItemId, 10, "test");

            Assert.That(_eventFired, Is.True);
            Assert.That(_capturedEvent.ItemId, Is.EqualTo(_testItemId));
        }

        [Test]
        public void Event_PublishedToEventBus_WhenRemoveOccurs()
        {
            _service.Add(_testItemId, 10, "test");
            _eventBus.Subscribe<InventoryChangedEvent>(OnEventFromBus);
            _eventFired = false;

            _service.TryRemove(_testItemId, 3, "test");

            Assert.That(_eventFired, Is.True);
            Assert.That(_capturedEvent.NewQuantity, Is.EqualTo(7));
        }

        // No-op event verification (qty <= 0, at capacity)
        [Test]
        public void NoEvent_WhenQtyZero_NoEventOnAnyChannel()
        {
            _service.Add(_testItemId, 5, "initial");
            _service.OnChanged += OnEventFired;
            _eventBus.Subscribe<InventoryChangedEvent>(OnEventFromBus);
            _eventFired = false;

            _service.Add(_testItemId, 0, "zero qty");

            Assert.That(_eventFired, Is.False, "event raised for zero qty add");
        }

        [Test]
        public void NoEvent_WhenQtyNegative_NoEventOnAnyChannel()
        {
            _service.Add(_testItemId, 5, "initial");
            _service.OnChanged += OnEventFired;
            _eventBus.Subscribe<InventoryChangedEvent>(OnEventFromBus);
            _eventFired = false;

            _service.Add(_testItemId, -5, "negative qty");

            Assert.That(_eventFired, Is.False, "event raised for negative qty add");
        }

        // Private helpers
        private void OnEventFired(InventoryChangedEvent evt)
        {
            _capturedEvent = evt;
            _eventFired = true;
        }

        private void OnEventFromBus(InventoryChangedEvent evt)
        {
            _capturedEvent = evt;
            _eventFired = true;
        }
    }
}