using UnityEngine;

namespace Louis.Core.Input
{
    /// <summary>
    /// Interface pour un fournisseur d'inputs bruts (contrôleurs XR, clavier, gamepad, etc.)
    /// Responsabilité: LIRE les inputs depuis un device
    /// </summary>
    public interface IInputSource
    {
        /// <summary>
        /// Nom identifiant la source (ex: "XR Controllers", "Keyboard", "Gamepad")
        /// </summary>
        string SourceName { get; }

        /// <summary>
        /// Vérifie si la source est actuellement active et connectée
        /// </summary>
        bool IsActive { get; }

        /// <summary>
        /// Lit une valeur float (trigger, grip, axis, etc.)
        /// </summary>
        /// <param name="inputName">Nom de l'input (ex: "Trigger", "Grip")</param>
        /// <param name="channel">Canal/main/device (0=Left, 1=Right pour XR)</param>
        float ReadFloat(string inputName, int channel = 0);

        /// <summary>
        /// Lit une valeur Vector2 (thumbstick, trackpad, mouse delta, etc.)
        /// </summary>
        /// <param name="inputName">Nom de l'input (ex: "Thumbstick", "MouseDelta")</param>
        /// <param name="channel">Canal/main/device</param>
        Vector2 ReadVector2(string inputName, int channel = 0);

        /// <summary>
        /// Lit un état bool (bouton pressé, touché, etc.)
        /// </summary>
        /// <param name="inputName">Nom de l'input (ex: "Primary", "Jump")</param>
        /// <param name="channel">Canal/main/device</param>
        bool ReadBool(string inputName, int channel = 0);
    }
}
