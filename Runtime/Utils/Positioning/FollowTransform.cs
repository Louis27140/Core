using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Louis.XR.Core.Utils.Positioning
{
    /// <summary>
    /// Permet de suivre la position et rotation d'un autre transform avec des options de smoothing
    /// </summary>

    public class FollowTransform : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Transform à suivre (si null, utilisera MainCamera)")]
        [SerializeField] private Transform targetReference;

        [Header("Configuration")]
        [Tooltip("Configuration de positionnement (Create > Louis > Positioning Config)")]
        [SerializeField] private RelativePositioningConfig positioningConfig;

        [SerializeField] private bool snapOnEnable = true;
        [SerializeField] private bool updateInUpdate = true;

        public Transform TargetReference
        {
            get => targetReference;
            set => targetReference = value;
        }

        private void Awake()
        {
            // Auto-find camera si pas de référence
            if (targetReference == null)
            {
                var mainCamera = Camera.main;
                if (mainCamera != null)
                {
                    targetReference = mainCamera.transform;
                }
            }

            // Créer config par défaut si nécessaire
            if (positioningConfig == null)
            {
                Debug.LogWarning($"[FollowTransform] Aucune config sur {gameObject.name}. Utilisation de valeurs par défaut.");
            }
        }

        private void OnEnable()
        {
            if (snapOnEnable && targetReference != null)
            {
                RelativePositioning.SnapToPosition(transform, targetReference, positioningConfig);
            }
        }

        private void Update()
        {
            if (updateInUpdate && targetReference != null)
            {
                RelativePositioning.ApplyPositioning(transform, targetReference, positioningConfig, Time.deltaTime);
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (targetReference != null && positioningConfig != null)
            {
                RelativePositioning.DrawGizmos(targetReference, positioningConfig, Color.yellow);
            }
        }
    }
}
