using UnityEngine;

namespace Louis.Core.Input
{
    /// <summary>
    /// Configuration globale des contextes d'input disponibles
    /// Similaire aux Layers Unity - assigné dans XRInputRouter
    /// </summary>
    [CreateAssetMenu(fileName = "InputContextSettings", menuName = "Core/Input/Input Context Settings")]
    public class InputContextSettings : ScriptableObject
    {
        [SerializeField]
        [Tooltip("Noms des contextes disponibles. Index = bit dans le masque.\nPlus haut dans la liste = plus haute priorité.")]
        private string[] contextNames = new string[]
        {
            "Default",
            "Locomotion",
            "Interaction",
            "UI",
            "Grab",
            "Tool"
        };

        /// <summary>
        /// Noms de tous les contextes disponibles
        /// </summary>
        public string[] ContextNames => contextNames;

        /// <summary>
        /// Nombre de contextes définis
        /// </summary>
        public int ContextCount => contextNames != null ? contextNames.Length : 0;

        /// <summary>
        /// Récupère l'index d'un contexte par son nom
        /// </summary>
        public int GetContextIndex(string contextName)
        {
            if (contextNames == null) return -1;
            
            for (int i = 0; i < contextNames.Length; i++)
            {
                if (contextNames[i] == contextName)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Récupère le nom d'un contexte par son index
        /// </summary>
        public string GetContextName(int index)
        {
            if (contextNames == null || index < 0 || index >= contextNames.Length)
                return "Unknown";
            return contextNames[index];
        }

        /// <summary>
        /// Vérifie si un contexte spécifique est inclus dans un masque
        /// </summary>
        public static bool IsContextInMask(int contextMask, int contextIndex)
        {
            return (contextMask & (1 << contextIndex)) != 0;
        }

        /// <summary>
        /// Créer un masque avec un seul contexte
        /// </summary>
        public static int CreateMask(int contextIndex)
        {
            return 1 << contextIndex;
        }

        /// <summary>
        /// Créer un masque avec plusieurs contextes
        /// </summary>
        public static int CreateMask(params int[] contextIndices)
        {
            int mask = 0;
            foreach (int index in contextIndices)
            {
                mask |= (1 << index);
            }
            return mask;
        }

        /// <summary>
        /// Masque pour "tous les contextes"
        /// </summary>
        public static int Everything => ~0;

        /// <summary>
        /// Masque pour "aucun contexte"
        /// </summary>
        public static int Nothing => 0;
    }
}
