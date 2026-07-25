using UnityEngine;

namespace LastWarRunner
{
    public class BulletSpin : MonoBehaviour
    {
        Vector3 _base;

        void Awake() => _base = transform.localScale;

        void Update()
        {
            float pulse = 1f + Mathf.Sin(Time.time * 28f) * 0.12f;
            transform.localScale = _base * pulse;
            transform.Rotate(0f, 400f * Time.deltaTime, 0f, Space.World);
        }
    }
}
