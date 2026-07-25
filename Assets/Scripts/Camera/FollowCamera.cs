using UnityEngine;

namespace LastWarRunner
{
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector3 offset = new Vector3(0f, 11.5f, -10.5f);
        [SerializeField] Vector3 lookOffset = new Vector3(0f, 1f, 16f);
        [SerializeField] float followSmooth = 9f;

        Vector3 _vel;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
                SnapToTarget();
        }

        void LateUpdate()
        {
            if (target == null)
                return;

            Vector3 desired = target.position + offset;
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref _vel, 1f / followSmooth);

            Vector3 lookPoint = target.position + lookOffset;
            var want = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, want, Time.deltaTime * followSmooth);
        }

        public void SnapToTarget()
        {
            if (target == null)
                return;

            transform.position = target.position + offset;
            transform.rotation = Quaternion.LookRotation((target.position + lookOffset) - transform.position, Vector3.up);
            _vel = Vector3.zero;
        }
    }
}
