using Louis.Core.Inventory;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Louis.Core.Inventory
{

    public class InventoryBehaviour : MonoBehaviour
    {
        public IInventory Inventory { get; private set; }

        private void Awake()
        {
            Inventory = new InventoryContainer();
        }
    }
}
