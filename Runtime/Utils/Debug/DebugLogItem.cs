using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Louis.Core.Utils.Debugger
{
    public class DebugLogItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private Image background;

        public void SetData(string message, LogType type, string stackTrace)
        {
            if (messageText != null)
                messageText.text = message;

            // Optionnel : coloration selon le type
            if (background != null)
            {
                switch (type)
                {
                    case LogType.Error:
                    case LogType.Exception:
                        background.color = new Color(0.4f, 0.1f, 0.1f);
                        break;
                    case LogType.Warning:
                        background.color = new Color(0.4f, 0.4f, 0.1f);
                        break;
                    default:
                        background.color = new Color(0.1f, 0.1f, 0.1f);
                        break;
                }
            }
        }
    }
}
