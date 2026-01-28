using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Louis.Core.Tools
{
    [DisallowMultipleComponent]
    public class FlashLightTool : MonoBehaviour, ITriggerTool
    {

        [SerializeField] private Material glassMaterial;

        private Light flashLight;

        [SerializeField] private bool isToggle = false;

        private void Awake()
        {
            flashLight = GetComponentInChildren<Light>();
            if (flashLight != null)
            {
                flashLight.enabled = false;
            }
        }

        public void OnTriggerPressed()
        {
            if(flashLight == null) return;

            if (isToggle)
            {
                ToogleLight(!flashLight.enabled);
            }
            else
            {
                ToogleLight(true);
            }
        }

        public void OnTriggerReleased()
        {
            if (flashLight == null) return;

            if (!isToggle)
            {
                ToogleLight(false);
            }
        }

        public void OnTriggerValue(float value)
        {
        }

        private void ToogleLight(bool state)
        {
            if (flashLight != null)
            {
                flashLight.enabled = state;
            }

            if (glassMaterial != null)
            {
                if (state)
                {
                    glassMaterial.EnableKeyword("_EMISSION");
                }
                else
                {
                    glassMaterial.DisableKeyword("_EMISSION");
                }
            }
        }


    }
}
