using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Louis.XR.Core.Utils.Positioning
{
    /// <summary>
    /// Configuration pour positionner un objet relativement à une référence (caméra, joueur, autre objet)
    /// Utilisable en XR, Desktop ou tout autre contexte
    /// </summary>
    [CreateAssetMenu(fileName = "RelativePositioningConfig", menuName = "Core/Positioning Config")]
    [Serializable]
    public class RelativePositioningConfig : ScriptableObject
    {
         [Header("Position")]
        [Tooltip("Offset en coordonnées locales (x=droite, y=haut, z=avant)")]
        public Vector3 localOffset = new Vector3(0.4f, -0.3f, 0.5f);
        
        [Header("Rotation")]
        [Tooltip("Suivre la rotation de la référence ?")]
        public bool followRotation = true;
        
        [Tooltip("Rotation locale additionnelle")]
        public Vector3 localRotationOffset = new Vector3(0, -45f, 0);
        
        [Tooltip("Verrouiller l'axe Y (toujours horizontal) ?")]
        public bool lockYAxis = true;
        
        [Header("Smoothing")]
        [Tooltip("Vitesse de suivi (0 = instantané)")]
        [Range(0f, 30f)]
        public float followSpeed = 10f;
        
        [Tooltip("Activer le smoothing de position ?")]
        public bool smoothPosition = true;
        
        [Tooltip("Activer le smoothing de rotation ?")]
        public bool smoothRotation = true;
    }
}
