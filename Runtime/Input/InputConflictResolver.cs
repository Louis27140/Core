namespace Louis.Core.Input
{
    /// <summary>
    /// Accesseur statique pour l'IInputConflictResolver global
    /// Permet aux InputDefinitions d'accéder au resolver sans référence directe au singleton
    /// </summary>
    public static class InputConflictResolver
    {
        private static IInputConflictResolver current;

        /// <summary>
        /// Instance actuelle du resolver de conflits
        /// Doit être assignée au runtime par le système d'input (ex: XRInputManager)
        /// </summary>
        public static IInputConflictResolver Current
        {
            get => current;
            set => current = value;
        }

        /// <summary>
        /// Vérifie si un resolver est actuellement assigné
        /// </summary>
        public static bool HasResolver => current != null;

        /// <summary>
        /// Réinitialise le resolver (utile pour les tests)
        /// </summary>
        public static void Reset() => current = null;
    }
}
