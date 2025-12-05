using System.Collections.Generic;
using UnityEngine;

namespace Louis.Core.Utils.Debugger
{

    public class DebugLoggerController : MonoBehaviour, IDebuggerLogger
    {
        [SerializeField] private Transform root;

        [SerializeField] private GameObject prefab;

        [SerializeField] private int maxEntries = 25;

        private Canvas canvas;

        private readonly List<DebugLogItem> items = new List<DebugLogItem>();
        private int nextIndex = 0;

        private void Awake()
        {
            if (root == null)
            {
                UnityEngine.Debug.LogError("[DebugLoggerController] Root n'est pas assigné.");
                enabled = false;
                return;
            }

            if (prefab == null)
            {
                Debug.LogError("[DebugLoggerController] Prefab n'est pas assigné.");
                enabled = false;
                return;
            }

            canvas = GetComponent<Canvas>();

            // Pré-instanciation des entrées
            for (int i = 0; i < maxEntries; i++)
            {
                var go = Instantiate(prefab, root);
                go.SetActive(false);

                var item = go.GetComponent<DebugLogItem>();
                if (item == null)
                {
                    Debug.LogError("[DebugLoggerController] Le prefab doit avoir un DebugLogItem.");
                    continue;
                }

                items.Add(item);
            }
        }

        private void Update()
        {
        }

        private void OnEnable()
        {
            Application.logMessageReceived += OnLogMessageReceived;
        }

        private void OnDisable()
        {
            Application.logMessageReceived -= OnLogMessageReceived;
        }

        private void OnLogMessageReceived(string condition, string stackTrace, LogType type)
        {
            if (items.Count == 0)
                return;

            var item = items[nextIndex];

            item.gameObject.SetActive(true);
            item.SetData(condition, type, stackTrace);

            nextIndex = (nextIndex + 1) % items.Count;
        }

        public void ToggleDebugger(bool isToggle)
        {
           canvas.enabled = isToggle;
        }
    }
}
