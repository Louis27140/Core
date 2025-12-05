using UnityEngine;

namespace Louis.Core.Openable
{

    [RequireComponent(typeof(HingeJoint))]
    public class HingeOpenable : OpenableBase
    {
        [SerializeField] private HingeJoint hinge;

        [SerializeField] private bool autoOpen = false;

        [SerializeField] private bool isLocked = false;

        private void Reset()
        {
            hinge = GetComponent<HingeJoint>();
        }

        protected override void Awake()
        {
            base.Awake();
            if (hinge == null)
                hinge = GetComponent<HingeJoint>();
        }

        private void FixedUpdate()
        {
            if (isLocked)
            {
                Lock();
            }


            if (!autoOpen && !isLocked)
            {
                float t = Mathf.InverseLerp(hinge.limits.min, hinge.limits.max, hinge.angle);
                UpdateDriver(t);
            }
        }
    }
}
