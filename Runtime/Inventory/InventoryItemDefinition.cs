using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Louis.Core.Inventory
{
    [CreateAssetMenu(fileName = "New Inventory Item Definition", menuName = "Core/Inventory/Item Definition")]
    public class InventoryItemDefinition : ScriptableObject
    {
        [SerializeField]
        private string _id;

        public string id => _id;
        public string displayName;
        public Sprite icon;
        public int maxStackSize = 1;
        public GameObject prefab;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(_id))
            {
                _id = Guid.NewGuid().ToString();
            }
        }

#if UNITY_EDITOR
        public void RegenerateId()
        {
            _id = Guid.NewGuid().ToString();
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
