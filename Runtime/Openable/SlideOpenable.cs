using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Louis.Core.Openable
{
    [RequireComponent(typeof(ConfigurableJoint))]
    public class SlideOpenable : OpenableBase
    {

        [SerializeField] private ConfigurableJoint slideJoint;

        private ConfigurableJoint saveJoint;

        private float closedPositionZ = 0f;

        private Vector3 lockLocalPos = Vector3.zero;
        private Quaternion lockLocalRot = Quaternion.identity;

        [SerializeField] private bool isLocked = false;

        private void Reset()
        {
            slideJoint = GetComponent<ConfigurableJoint>();
        }

        protected override void Awake()
        {
            base.Awake();
            if (slideJoint == null)
                slideJoint = GetComponent<ConfigurableJoint>();

            closedPositionZ = slideJoint.transform.localPosition.z;
        }

        private void FixedUpdate()
        {
            if (slideJoint == null)
                return;

            if (isLocked)
            {
                Lock();
                return;
            }


            float currentZ = slideJoint.transform.localPosition.z;

            // Écart par rapport à la position fermée (dans les 2 sens)
            float delta = Mathf.Abs(currentZ - closedPositionZ);

            // 0 = fermé, 1 = à la distance max autorisée
            float t = Mathf.InverseLerp(0f, slideJoint.linearLimit.limit, delta);

            UpdateDriver(t);
        }
    }
}
