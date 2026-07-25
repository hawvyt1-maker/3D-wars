using UnityEngine;

namespace LastWarRunner
{
    public class ApproachingPickup : MonoBehaviour
    {
        float _speed = 8f;
        float _despawnZ = 1f;

        public void Configure(float despawnZ, float speed)
        {
            _despawnZ = despawnZ;
            _speed = speed;
        }

        void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
                return;

            Vector3 pos = transform.position;
            pos.z -= _speed * Time.deltaTime;
            transform.position = pos;

            if (pos.z < _despawnZ)
                Destroy(gameObject);
        }
    }
}
