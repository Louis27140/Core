using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Louis.XR.Core.Utils.Positioning
{
    /// <summary>
    /// Permet de positionner un objet relativement à une référence (caméra, joueur, autre objet)
    /// Utilisable en XR, Desktop ou tout autre contexte
    /// </summary>

    public static class RelativePositioning
    {
        /// <summary>
        /// Calcule la position cible en world space
        /// </summary>
        public static Vector3 CalculateTargetPosition(Transform reference, RelativePositioningConfig config)
        {
            if (config == null || reference == null) return Vector3.zero;
            
            return reference.TransformPoint(config.localOffset);
        }

        /// <summary>
        /// Calcule la rotation cible en world space
        /// </summary>
        public static Quaternion CalculateTargetRotation(Transform reference, RelativePositioningConfig config)
        {
            if (config == null || !config.followRotation || reference == null)
                return Quaternion.identity;

            Quaternion baseRotation = reference.rotation;
            
            if (config.lockYAxis)
            {
                // Garder seulement la rotation Y
                Vector3 forward = baseRotation * Vector3.forward;
                forward.y = 0;
                if (forward.sqrMagnitude > 0.001f)
                {
                    baseRotation = Quaternion.LookRotation(forward.normalized);
                }
            }
            
            return baseRotation * Quaternion.Euler(config.localRotationOffset);
        }

        /// <summary>
        /// Applique le positionnement sur un transform avec smoothing
        /// </summary>
        public static void ApplyPositioning(Transform target, Transform reference, RelativePositioningConfig config, float deltaTime)
        {
            if (target == null || config == null || reference == null) return;

            Vector3 targetPosition = CalculateTargetPosition(reference, config);
            Quaternion targetRotation = CalculateTargetRotation(reference, config);
            
            if (config.smoothPosition && config.followSpeed > 0)
            {
                target.position = Vector3.Lerp(target.position, targetPosition, deltaTime * config.followSpeed);
            }
            else
            {
                target.position = targetPosition;
            }
            
            if (config.followRotation)
            {
                if (config.smoothRotation && config.followSpeed > 0)
                {
                    target.rotation = Quaternion.Lerp(target.rotation, targetRotation, deltaTime * config.followSpeed);
                }
                else
                {
                    target.rotation = targetRotation;
                }
            }
        }

        /// <summary>
        /// Positionne instantanément (sans smooth)
        /// </summary>
        public static void SnapToPosition(Transform target, Transform reference, RelativePositioningConfig config)
        {
            if (target == null || config == null || reference == null) return;

            target.position = CalculateTargetPosition(reference, config);
            if (config.followRotation)
            {
                target.rotation = CalculateTargetRotation(reference, config);
            }
        }

        /// <summary>
        /// Dessine des gizmos pour visualiser la position cible
        /// </summary>
        public static void DrawGizmos(Transform reference, RelativePositioningConfig config, Color color)
        {
            if (reference == null || config == null) return;

            Gizmos.color = color;
            Vector3 targetPos = CalculateTargetPosition(reference, config);
            Quaternion targetRot = CalculateTargetRotation(reference, config);
            
            // Cube de position
            Gizmos.DrawWireCube(targetPos, Vector3.one * 0.1f);
            
            // Ligne depuis la référence
            Gizmos.DrawLine(reference.position, targetPos);
            
            // Axes de rotation
            if (config.followRotation)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawRay(targetPos, targetRot * Vector3.right * 0.2f);
                Gizmos.color = Color.green;
                Gizmos.DrawRay(targetPos, targetRot * Vector3.up * 0.2f);
                Gizmos.color = Color.blue;
                Gizmos.DrawRay(targetPos, targetRot * Vector3.forward * 0.2f);
            }
        }
    }
}
