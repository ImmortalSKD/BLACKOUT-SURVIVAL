using UnityEngine;
using Blackout.Core;

namespace Blackout.Inventory
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "Data/Items/Item Definition", order = 100)]
    public class ItemDefinition : ScriptableObject, ISerializationCallbackReceiver
    {
        [Header("Identification")]
        [SerializeField] private string _id = System.Guid.NewGuid().ToString();
        [SerializeField] private string _displayName = "Unnamed Item";

        [Header("Properties")]
        [SerializeField] private Sprite _icon;
        [SerializeField] private int _maxStack = 1;
        [SerializeField] private ItemCategory _category = ItemCategory.Misc;
        [SerializeField] private string[] _tags = new string[0];

        // Runtime-access properties
        public ItemId Id => new ItemId(_id);
        public string DisplayName => _displayName;
        public Sprite Icon => _icon;
        public int MaxStack => _maxStack;
        public ItemCategory Category => _category;
        public string[] Tags => _tags;

        // Validation
        public void OnValidate()
        {
            if (string.IsNullOrEmpty(_id))
                _id = System.Guid.NewGuid().ToString();
            if (_maxStack < 1)
                _maxStack = 1;
        }

        public void OnBeforeSerialize() { }
        public void OnAfterDeserialize() { }
    }
}