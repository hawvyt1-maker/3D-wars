using UnityEngine;

namespace LastWarRunner
{
    public class BulletSpin : MonoBehaviour
    {
        void Update()
        {
            transform.Rotate(0f, 0f, 720f * Time.deltaTime, Space.Self);
            transform.localScale = Vector3.one * (0.9f + Mathf.Sin(Time.time * 30f) * 0.1f);
        }
    }
}
