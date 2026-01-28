using System;
using System.Collections.Generic;

namespace Louis.Core.Inventory
{
    public interface IInventory
    {
        event Action OnChanged;

        bool TryAdd(InventoryItemDefinition def, int amount = 1);
        bool TryRemove(InventoryItemDefinition def, int amount = 1);

        int GetCount(InventoryItemDefinition def);

        IReadOnlyDictionary<InventoryItemDefinition, int> GetAll();
    }
}
