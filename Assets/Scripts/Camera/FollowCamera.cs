using UnityEngine;

namespace LastWarRunner
{
    public class FollowCamera : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector3 offset = new Vector3(0f, 12f, -11f);
        [SerializeField] Vector3 lookOffset = new Vector3(0f, 0.5f, 18f);
        [SerializeField] float followSmooth = 10f;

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
            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * followSmooth);

            Vector3 lookPoint = target.position + lookOffset;
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(lookPoint - transform.position, Vector3.up),
                Time.deltaTime * followSmooth);
        }

        public void SnapToTarget()
        {
            if (target == null)
                return;

            transform.position = target.position + offset;
            transform.rotation = Quaternion.LookRotation((target.position + lookOffset) - transform.position, Vector3.up);
        }
    }
}
