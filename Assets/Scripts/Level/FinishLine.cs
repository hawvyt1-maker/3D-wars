using UnityEngine;

namespace LastWarRunner
{
    public class FinishLine : MonoBehaviour
    {
        bool _triggered;

        void OnTriggerEnter(Collider other)
        {
            if (_triggered)
                return;

            if (other.GetComponentInParent<CrowdController>() == null)
                return;

            _triggered = true;
            GameManager.Instance?.WinLevel();
        }
    }
}
