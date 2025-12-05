using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Louis.Core.Keyboard
{

    public class KeyboardRenderer : MonoBehaviour
    {
        [SerializeField] private KeyboardLayout keyboardLayout;
        [SerializeField] private KeyboardController KeyboardController;
        [SerializeField] private GameObject rowPrefab;
        [SerializeField] private GameObject keyButtonPrefab;

        // Start is called before the first frame update
        void Start()
        {
            foreach (var row in keyboardLayout.rows)
            {
                var rowGo = Instantiate(rowPrefab, transform);

                foreach (var key in row.keys)
                {
                    var k = key.label;

                    var go = Instantiate(keyButtonPrefab, rowGo.transform);
                    var btn = go.GetComponent<Button>();
                    var text = go.GetComponentInChildren<TMP_Text>();

                    var le = go.GetComponent<LayoutElement>();
                    if (le != null)
                    {
                        // taille de base
                        le.preferredWidth = 50;
                        le.preferredHeight = 50;

                        switch (k)
                        {
                            case "[SPACE]":
                                le.preferredWidth = 300;
                                break;
                            case "[BACKSPACE]":
                            case "[ENTER]":
                                le.preferredWidth = 200;
                                break;
                        }
                    }

                    text.text = k;
                    btn.onClick.AddListener(() => HandleKey(k));
                }
            }
        }

        void HandleKey(string key)
        {
            switch (key)
            {
                case "[BACKSPACE]": KeyboardController.Backspace(); break;
                case "[SPACE]": KeyboardController.PressKey(" "); break;
                case "[ENTER]": KeyboardController.Submit(); break;
                default: KeyboardController.PressKey(key); break;
            }
        }
    }
}
