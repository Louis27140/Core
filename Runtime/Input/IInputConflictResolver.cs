namespace Louis.Core.Input
{
    /// <summary>
    /// Interface pour la gestion des conflits d'input via système de priorités et claiming
    /// Responsabilité: Déterminer si un input peut être lu en fonction des claims actifs
    /// </summary>
    public interface IInputConflictResolver
    {
        /// <summary>
        /// Vérifie si un input peut être lu à une priorité donnée
        /// </summary>
        /// <param name="inputKey">Clé unique de l'input (générée depuis inputName + channel)</param>
        /// <param name="priority">Priorité du demandeur</param>
        /// <returns>True si l'input peut être lu, False si bloqué par un claim de priorité supérieure</returns>
        bool CanRead(string inputKey, InputPriority priority);

        /// <summary>
        /// Tente de revendiquer un input avec une priorité donnée
        /// Empêche les autres systèmes de priorité inférieure de lire cet input
        /// </summary>
        /// <param name="inputKey">Clé unique de l'input</param>
        /// <param name="priority">Priorité du claim</param>
        /// <param name="owner">Objet propriétaire du claim (pour debug)</param>
        /// <returns>True si le claim a réussi, False si un claim de priorité supérieure existe déjà</returns>
        bool TryClaimInput(string inputKey, InputPriority priority, object owner);

        /// <summary>
        /// Libère un claim d'input
        /// </summary>
        /// <param name="inputKey">Clé unique de l'input</param>
        /// <param name="owner">Objet propriétaire du claim à libérer</param>
        void ReleaseInput(string inputKey, object owner);

        /// <summary>
        /// Génère une clé unique pour un input basée sur son nom et son channel
        /// </summary>
        /// <param name="inputName">Nom de l'input (ex: "Thumbstick")</param>
        /// <param name="channel">Channel (ex: 0=Left, 1=Right)</param>
        /// <returns>Clé unique (ex: "Thumbstick_0")</returns>
        string GetInputKey(string inputName, int channel);
    }
}
