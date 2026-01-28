using UnityEngine;

namespace Louis.Core.Input
{
    /// <summary>
    /// Type d'input pour validation
    /// </summary>
    public enum InputType
    {
        Float,
        Vector2,
        Bool
    }

    /// <summary>
    /// Configuration d'un binding input - Serializable pour l'Inspector
    /// Définit QUEL input lire et sur QUEL canal/device
    /// </summary>
    [System.Serializable]
    public struct InputBinding
    {
        [Tooltip("Nom de l'input à lire (ex: 'Thumbstick', 'Primary', 'Trigger')")]
        public string inputName;

        [Tooltip("Type d'input attendu")]
        public InputType inputType;

        [Tooltip("Canal/Device/Main (0=Left, 1=Right pour XR)")]
        public int channel;

        public InputBinding(string inputName, InputType inputType, int channel = 0)
        {
            this.inputName = inputName;
            this.inputType = inputType;
            this.channel = channel;
        }

        public override string ToString()
        {
            return $"{inputName} ({inputType}) [Channel {channel}]";
        }
    }
}
