using System;
using System.Collections.Generic;

namespace Louis.Core.Inventory
{
    public class InventoryContainer : IInventory
    {
        public event Action OnChanged;

        private readonly Dictionary<InventoryItemDefinition, int> _counts = new();

        public bool TryAdd(InventoryItemDefinition def, int amount = 1)
        {
            if (def == null || amount <= 0) return false;

            _counts.TryGetValue(def, out int count);
            _counts[def] = count + amount;

            OnChanged?.Invoke();
            return true;
        }

        public bool TryRemove(InventoryItemDefinition def, int amount = 1)
        {
            if (!_counts.TryGetValue(def, out int count) || count < amount)
                return false;

            count -= amount;
            if (count <= 0) _counts.Remove(def);
            else _counts[def] = count;

            OnChanged?.Invoke();
            return true;
        }

        public int GetCount(InventoryItemDefinition def)
            => def != null && _counts.TryGetValue(def, out int value) ? value : 0;

        public IReadOnlyDictionary<InventoryItemDefinition, int> GetAll()
            => _counts;
    }
}
