using UnityEngine;

namespace LastWarRunner
{
    public enum CartoonAnimMode
    {
        IdleCute,
        WalkMarch,
        BossStomp
    }

    public class CartoonAnim : MonoBehaviour
    {
        public CartoonAnimMode Mode = CartoonAnimMode.IdleCute;
        public float Speed = 1f;

        Transform _legL, _legR, _armL, _armR, _torso, _head, _weapon;
        float _groundY;
        bool _hasGround;
        float _phase;
        float _hit;
        float _baseScale = 1f;

        void Awake()
        {
            _phase = Random.Range(0f, 10f);
            _baseScale = transform.localScale.x;
            _legL = transform.Find("LegL");
            _legR = transform.Find("LegR");
            _armL = transform.Find("ArmL");
            _armR = transform.Find("ArmR");
            _torso = transform.Find("Torso");
            _head = transform.Find("Head");
            _weapon = transform.Find("Gun") ?? transform.Find("Rifle") ?? transform.Find("Club");
            CapturePose();
        }

        public void CapturePose()
        {
            _groundY = transform.localPosition.y;
            _hasGround = true;
            _baseScale = transform.localScale.x;
        }

        public void PlayHitReact() => _hit = 1f;

        void LateUpdate()
        {
            if (!_hasGround) CapturePose();

            _hit = Mathf.MoveTowards(_hit, 0f, Time.deltaTime * 5f);
            float t = Time.time * Speed * (Mode == CartoonAnimMode.WalkMarch ? 1.5f : 1.1f) + _phase;

            float bob = 0f;
            if (Mode == CartoonAnimMode.IdleCute)
            {
                bob = Mathf.Sin(t) * 0.025f;
                SoftIdle(t);
            }
            else
            {
                float amp = Mode == CartoonAnimMode.BossStomp ? 0.1f : 0.06f;
                bob = Mathf.Abs(Mathf.Sin(t)) * amp;
                Walk(t, Mode == CartoonAnimMode.BossStomp ? 22f : 32f);
            }

            var lp = transform.localPosition;
            transform.localPosition = new Vector3(lp.x, _groundY + bob, lp.z);

            if (_hit > 0f)
            {
                float s = Mathf.Sin(_hit * Mathf.PI) * 0.12f;
                transform.localScale = new Vector3(_baseScale * (1f + s), _baseScale * (1f - s), _baseScale * (1f + s));
            }
            else
            {
                transform.localScale = Vector3.one * _baseScale;
            }
        }

        void SoftIdle(float t)
        {
            if (_torso) _torso.localRotation = Quaternion.Euler(Mathf.Sin(t) * 2f, Mathf.Sin(t * 0.4f) * 3f, 0f);
            if (_head) _head.localRotation = Quaternion.Euler(Mathf.Sin(t * 1.2f) * 3f, Mathf.Sin(t * 0.5f) * 6f, 0f);
            if (_armL) _armL.localRotation = Quaternion.Euler(0f, 0f, 6f + Mathf.Sin(t) * 4f);
            if (_armR) _armR.localRotation = Quaternion.Euler(0f, 0f, -6f - Mathf.Sin(t + 0.3f) * 4f);
        }

        void Walk(float t, float deg)
        {
            float s = Mathf.Sin(t);
            if (_legL) _legL.localRotation = Quaternion.Euler(s * deg, 0f, 0f);
            if (_legR) _legR.localRotation = Quaternion.Euler(-s * deg, 0f, 0f);
            if (_armL) _armL.localRotation = Quaternion.Euler(-s * deg * 0.7f, 0f, 8f);
            if (_armR) _armR.localRotation = Quaternion.Euler(s * deg * 0.7f, 0f, -8f);
            if (_torso) _torso.localRotation = Quaternion.Euler(Mathf.Sin(t * 2f) * 3f, s * 5f, 0f);
            if (_head) _head.localRotation = Quaternion.Euler(-Mathf.Abs(s) * 4f, s * 6f, 0f);
        }
    }
}
