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

        Transform _legL;
        Transform _legR;
        Transform _armL;
        Transform _armR;
        Transform _torso;
        Transform _head;
        Transform _weapon;

        float _groundY;
        bool _hasGround;
        float _phase;
        float _hitSquash;
        float _baseScale = 1f;

        void Awake()
        {
            _phase = Random.Range(0f, Mathf.PI * 2f);
            _baseScale = transform.localScale.x;
            Cache("LegL", ref _legL);
            Cache("LegR", ref _legR);
            Cache("ArmL", ref _armL);
            Cache("ArmR", ref _armR);
            Cache("Torso", ref _torso);
            Cache("Head", ref _head);
            Cache("Gun", ref _weapon);
            if (_weapon == null) Cache("Club", ref _weapon);
            if (_weapon == null) Cache("Rifle", ref _weapon);
            CapturePose();
        }

        void Cache(string n, ref Transform t)
        {
            var c = transform.Find(n);
            if (c != null) t = c;
        }

        public void CapturePose()
        {
            _groundY = transform.localPosition.y;
            _hasGround = true;
            _baseScale = transform.localScale.x;
        }

        public void PlayHitReact()
        {
            _hitSquash = 1f;
        }

        void LateUpdate()
        {
            if (!_hasGround)
                CapturePose();

            _hitSquash = Mathf.MoveTowards(_hitSquash, 0f, Time.deltaTime * 4.5f);
            float t = Time.time * Speed * ModeSpeed() + _phase;

            float bob;
            switch (Mode)
            {
                case CartoonAnimMode.WalkMarch:
                    bob = Mathf.Abs(Mathf.Sin(t)) * 0.09f;
                    AnimateWalk(t, 40f);
                    break;
                case CartoonAnimMode.BossStomp:
                    bob = Mathf.Abs(Mathf.Sin(t)) * 0.16f;
                    AnimateWalk(t, 26f);
                    break;
                default:
                    bob = Mathf.Sin(t) * 0.05f;
                    AnimateIdle(t);
                    break;
            }

            var lp = transform.localPosition;
            transform.localPosition = new Vector3(lp.x, _groundY + bob, lp.z);

            if (_hitSquash > 0f)
            {
                float squash = Mathf.Sin(_hitSquash * Mathf.PI);
                transform.localScale = new Vector3(
                    _baseScale * (1f + squash * 0.2f),
                    _baseScale * (1f - squash * 0.2f),
                    _baseScale * (1f + squash * 0.2f));
            }
            else
            {
                transform.localScale = Vector3.one * _baseScale;
            }
        }

        float ModeSpeed()
        {
            if (Mode == CartoonAnimMode.BossStomp) return 1.05f;
            if (Mode == CartoonAnimMode.WalkMarch) return 1.7f;
            return 1.25f;
        }

        void AnimateIdle(float t)
        {
            if (_torso != null)
                _torso.localRotation = Quaternion.Euler(Mathf.Sin(t * 0.8f) * 3f, Mathf.Sin(t * 0.5f) * 5f, 0f);
            if (_head != null)
                _head.localRotation = Quaternion.Euler(Mathf.Sin(t * 1.4f) * 6f, Mathf.Sin(t * 0.65f) * 12f, 0f);
            if (_armL != null)
                _armL.localRotation = Quaternion.Euler(0f, 0f, 10f + Mathf.Sin(t) * 8f);
            if (_armR != null)
                _armR.localRotation = Quaternion.Euler(0f, 0f, -10f - Mathf.Sin(t + 0.5f) * 8f);
            if (_weapon != null)
                _weapon.localRotation = Quaternion.Euler(Mathf.Sin(t * 2.2f) * 5f, 0f, 0f);
        }

        void AnimateWalk(float t, float legAngle)
        {
            float swing = Mathf.Sin(t);
            if (_legL != null) _legL.localRotation = Quaternion.Euler(swing * legAngle, 0f, 0f);
            if (_legR != null) _legR.localRotation = Quaternion.Euler(-swing * legAngle, 0f, 0f);
            if (_armL != null) _armL.localRotation = Quaternion.Euler(-swing * legAngle * 0.75f, 0f, 12f);
            if (_armR != null) _armR.localRotation = Quaternion.Euler(swing * legAngle * 0.75f, 0f, -12f);
            if (_torso != null) _torso.localRotation = Quaternion.Euler(Mathf.Sin(t * 2f) * 5f, swing * 8f, 0f);
            if (_head != null) _head.localRotation = Quaternion.Euler(-Mathf.Abs(swing) * 7f, swing * 10f, 0f);
        }
    }
}
