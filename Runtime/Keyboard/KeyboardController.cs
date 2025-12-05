using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Louis.Core.Keyboard
{

    public class KeyboardController : MonoBehaviour
    {
        [SerializeField] private string currentText = "";

        public string CurrentText { get => currentText; 
            set 
            {
                currentText = value;
            }
        }

        public event Action<string> OnTextChanged;
        public event Action<string> OnSubmit;

        public void PressKey(string c)
        {
            currentText += c;
            OnTextChanged?.Invoke(currentText);

        }

        public void Backspace()
        {
            if (string.IsNullOrEmpty(currentText))
                return;

            currentText = currentText[..^1];
            OnTextChanged?.Invoke(currentText);
        }

        public void Submit()
        {
            OnSubmit?.Invoke(currentText);
        }
    }

}
