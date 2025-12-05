using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Louis.Core.Keyboard
{

    [System.Serializable]
    public class KeyDefinition
    {
        public string label;
    }

    [System.Serializable]
    public class KeyboardRow
    {
        public List<KeyDefinition> keys = new List<KeyDefinition>();
    }

    [CreateAssetMenu(fileName = "KeyboardLayout", menuName = "Core/Keyboard Layout")]
    public class KeyboardLayout : ScriptableObject
    {
        public List<KeyboardRow> rows = new List<KeyboardRow>();
    }
}
