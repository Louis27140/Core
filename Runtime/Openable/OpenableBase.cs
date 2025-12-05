using UnityEngine;

namespace Louis.Core.Openable
{

    public abstract class OpenableBase : MonoBehaviour
    {
        public enum OpenableState
        {
            Closed,
            HalfOpened,
            Opened,
            Locked
        }

        [SerializeField]
        private OpenableState currentState = OpenableState.Closed;
        public OpenableState CurrentState => currentState;

        public Rigidbody rb;

        [SerializeField, Range(0f, 1f)]
        private float progress = 0f;
        public float Progress => progress;

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody>();
            if (rb == null)
            {
                Debug.LogWarning("OpenableBase requires a Rigidbody component. Adding one.");
            }
        }

        protected void UpdateDriver(float t)
        {
            if (currentState == OpenableState.Locked) return;

            t = Mathf.Clamp01(t);
            progress = t;

            if (t <= 0.1f) currentState = OpenableState.Closed;
            else if (t >= 0.1f && t <= 0.9f) currentState = OpenableState.HalfOpened;
            else currentState = OpenableState.Opened;
        }

        protected virtual void Lock()
        {
            currentState = OpenableState.Locked;

            rb.isKinematic = true;
        }

        protected virtual void Unlock()
        {
            rb.isKinematic = false;
        }
    }
}
