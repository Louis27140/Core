namespace Louis.Core.Input
{
    /// <summary>
    /// Niveaux de priorité pour les consumers d'input
    /// Plus le nombre est élevé, plus la priorité est haute
    /// </summary>
    public enum InputPriority
    {
        /// <summary>
        /// Priorité la plus basse - UI, menus contextuels
        /// </summary>
        Low = 0,

        /// <summary>
        /// Priorité normale - Téléportation, locomotion libre
        /// </summary>
        Normal = 100,

        /// <summary>
        /// Priorité haute - Grab d'objet, interactions directes
        /// </summary>
        High = 200,

        /// <summary>
        /// Priorité système - UI critique, pause
        /// </summary>
        System = 300
    }
}
