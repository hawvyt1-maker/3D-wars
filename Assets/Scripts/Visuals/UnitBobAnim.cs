using UnityEngine;

namespace LastWarRunner
{
    public class UnitBobAnim : MonoBehaviour
    {
        [SerializeField] float speed = 7f;
        [SerializeField] float swayYaw = 6f;
        [SerializeField] float swayPitch = 3f;

        float _phase;
        Vector3 _baseScale;

        void Awake()
        {
            _phase = Random.Range(0f, Mathf.PI * 2f);
            _baseScale = transform.localScale;
            speed += Random.Range(-1.2f, 1.2f);
        }

        void LateUpdate()
        {
            float t = Time.time * speed + _phase;
            transform.localRotation = Quaternion.Euler(Mathf.Sin(t) * swayPitch, Mathf.Sin(t * 0.7f) * swayYaw, 0f);
            float pulse = 1f + Mathf.Sin(t * 2f) * 0.02f;
            transform.localScale = _baseScale * pulse;
        }
    }
}
