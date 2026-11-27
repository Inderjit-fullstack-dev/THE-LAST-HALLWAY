using UnityEngine;

namespace TheLastHallway.CameraSystem
{
    /// <summary>
    /// Smoothly follows a target on the X/Y plane, with an optional horizontal clamp
    /// so the camera never shows past the ends of a hallway.
    /// Temporary until a Cinemachine-based rig is evaluated (see GAME_ARCHITECTURE.md).
    /// </summary>
    [DisallowMultipleComponent]
    public class CameraFollow2D : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector2 offset = new Vector2(0f, 1.5f);

        [Header("Smoothing")]
        [Tooltip("Approximate time (seconds) the camera takes to catch up. Higher = heavier, more dread.")]
        [SerializeField, Min(0f)] private float smoothTime = 0.25f;

        [Header("Horizontal Bounds")]
        [SerializeField] private bool clampX = true;
        [SerializeField] private float minX = -10f;
        [SerializeField] private float maxX = 10f;

        private Vector3 velocity;

        public Transform Target
        {
            get => target;
            set => target = value;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desired = new Vector3(
                target.position.x + offset.x,
                target.position.y + offset.y,
                transform.position.z);

            if (clampX)
            {
                desired.x = Mathf.Clamp(desired.x, minX, maxX);
            }

            transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        }

        /// <summary>Jumps straight to the target, e.g. after a scene load or respawn.</summary>
        public void SnapToTarget()
        {
            if (target == null) return;
            Vector3 p = new Vector3(target.position.x + offset.x, target.position.y + offset.y, transform.position.z);
            if (clampX) p.x = Mathf.Clamp(p.x, minX, maxX);
            transform.position = p;
            velocity = Vector3.zero;
        }
    }
}
