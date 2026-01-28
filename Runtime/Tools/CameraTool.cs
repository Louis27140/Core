using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Louis.Core.Tools
{
    [DisallowMultipleComponent]
    public class CameraTool : MonoBehaviour, ITriggerTool
    {
        [SerializeField] private RenderTexture renderTexture;
        [SerializeField] private Transform pictureOut;
        private Camera _camera;
        [SerializeField] private GameObject picturePrefab;
        [SerializeField] private float _ejectionDistance = 0.2f;
        [SerializeField] private float _ejectionDuration = 0.4f;

        private void Awake()
        {
            _camera = GetComponentInChildren<Camera>();
        }

        void Start()
        {
        }

        void Update()
        {
        }

        public void OnTriggerPressed()
        {
            if (picturePrefab == null)
            {
                Debug.LogWarning($"{nameof(CameraTool)}: {nameof(picturePrefab)} non assigné.");
                return;
            }

            if (pictureOut == null)
            {
                Debug.LogWarning($"{nameof(CameraTool)}: {nameof(pictureOut)} non assigné.");
                return;
            }

            var material = CreateMaterialFromRenderTexture();

            // Instancie exactement au point d'éjection, parenté pour suivre le parent (comme un polaroid)
            var instance = Instantiate(picturePrefab, pictureOut.position, pictureOut.rotation);
            instance.transform.SetParent(pictureOut, worldPositionStays: true);

            // Assure un Rigidbody et neutralise la physique pendant la sortie
            var rb = instance.GetComponent<Rigidbody>();
            if (rb == null)
            {
                rb = instance.AddComponent<Rigidbody>();
            }
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            if (material != null)
            {
                var renderer = instance.GetComponentInChildren<Renderer>();
                if (renderer != null)
                {
                    renderer.material = material;
                }
                else
                {
                    Debug.LogWarning($"{nameof(CameraTool)}: Aucun Renderer trouvé sur l'instance pour appliquer la texture.");
                }
            }

            // Empêche temporairement le grab pendant l'animation d'éjection
            StartCoroutine(AnimateEjectionAndEnableGrab(instance, pictureOut, _ejectionDistance, _ejectionDuration));
        }

        public void OnTriggerReleased()
        {
        }

        public void OnTriggerValue(float value)
        {
        }

        private Material CreateMaterialFromRenderTexture()
        {
            if (renderTexture == null)
            {
                Debug.LogWarning($"{nameof(CameraTool)}: RenderTexture non assignée.");
                return null;
            }

            var previous = RenderTexture.active;
            RenderTexture.active = renderTexture;

            try
            {
                var width = renderTexture.width;
                var height = renderTexture.height;

                var texture = new Texture2D(width, height, TextureFormat.RGBA32, false, false);
                var rect = new Rect(0, 0, width, height);
                texture.ReadPixels(rect, 0, 0, false);
                texture.Apply(false, false);

#if UNITY_EDITOR
                texture.name = "CameraToolSnapshot";
#endif

                var shader = Shader.Find("Unlit/Texture");
                if (shader == null)
                {
                    Debug.LogWarning($"{nameof(CameraTool)}: Shader 'Unlit/Texture' introuvable.");
                    return null;
                }

                var material = new Material(shader)
                {
#if UNITY_EDITOR
                    name = "CameraToolMaterial"
#endif
                };

                material.mainTexture = texture;
                return material;
            }
            finally
            {
                RenderTexture.active = previous;
            }
        }

        private IEnumerator AnimateEjectionAndEnableGrab(GameObject instance, Transform origin, float distance, float duration)
        {
            // XRGrabInteractable si disponible
            var xrGrabType = System.Type.GetType("UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable, Unity.XR.Interaction.Toolkit");
            Component xrGrab = null;
            if (xrGrabType != null)
            {
                xrGrab = instance.GetComponent(xrGrabType);
            }

            // Désactive l'interaction et stabilise la physique pendant l'animation
            bool previousInteractableEnabled = true;
            if (xrGrab != null)
            {
                var enabledProp = xrGrabType.GetProperty("enabled");
                previousInteractableEnabled = (bool)enabledProp.GetValue(xrGrab, null);
                enabledProp.SetValue(xrGrab, false, null);
            }

            var rb = instance.GetComponent<Rigidbody>();
            bool hadRb = rb != null;
            bool previousKinematic = false;
            bool previousUseGravity = false;

            if (hadRb)
            {
                previousKinematic = rb.isKinematic;
                previousUseGravity = rb.useGravity;

                // Reste cinématique et sans gravité pour suivre l'appareil (reste accroché)
                rb.isKinematic = true;
                rb.useGravity = false;
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            var colliders = instance.GetComponentsInChildren<Collider>();
            var previousColliderStates = new List<bool>(colliders.Length);
            foreach (var c in colliders)
            {
                previousColliderStates.Add(c.enabled);
                c.enabled = false;
            }

            // Anime en espace local pour rester aligné à la sortie et suivre le parent
            Vector3 startLocalPos = instance.transform.localPosition;
            Quaternion startLocalRot = instance.transform.localRotation;
            Vector3 endLocalPos = startLocalPos + Vector3.up * Mathf.Max(0f, distance);
            Quaternion endLocalRot = Quaternion.identity;

            float t = 0f;
            duration = Mathf.Max(0.01f, duration);
            while (t < duration)
            {
                t += Time.deltaTime;
                float lerp = Mathf.Clamp01(t / duration);
                instance.transform.localPosition = Vector3.Lerp(startLocalPos, endLocalPos, lerp);
                instance.transform.localRotation = Quaternion.Slerp(startLocalRot, endLocalRot, lerp);
                yield return null;
            }

            instance.transform.localPosition = endLocalPos;
            instance.transform.localRotation = endLocalRot;

            // NE PAS détacher : reste accroché à l'appareil photo (pictureOut comme parent)
            // instance.transform.SetParent(null, worldPositionStays: true); // supprimé

            // Réactive le grab si nécessaire (optionnel selon UX, ici on restaure l'état)
            if (xrGrab != null)
            {
                var enabledProp = xrGrabType.GetProperty("enabled");
                enabledProp.SetValue(xrGrab, previousInteractableEnabled, null);
            }

            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = previousColliderStates[i];
            }

            // Reste cinématique et sans gravité pour suivre l'appareil
            if (hadRb)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
    }
}
