using UnityEngine;

namespace LastWarRunner
{
    /// <summary>
    /// Player stays at fixed Z; only steers left/right while waves approach.
    /// </summary>
    public class PlayerMover : MonoBehaviour
    {
        [SerializeField] float laneHalfWidth = 4.2f;
        [SerializeField] float horizontalSensitivity = 0.025f;
        [SerializeField] float horizontalSmooth = 14f;
        [SerializeField] float fixedZ = 2f;

        float _targetX;
        bool _dragging;
        Vector2 _lastPointer;

        public bool CanMove { get; set; }

        public void ApplyUpgrades()
        {
            // Speed upgrades make lateral control snappier in hold-the-line mode.
            horizontalSmooth = 12f + PlayerProgress.SpeedLevel * 1.2f;
        }

        void Update()
        {
            Vector3 pos = transform.position;
            pos.z = fixedZ;

            if (!CanMove || GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            {
                transform.position = pos;
                return;
            }

            HandleInput();

            float nextX = Mathf.Lerp(pos.x, _targetX, Time.deltaTime * horizontalSmooth);
            pos.x = Mathf.Clamp(nextX, -laneHalfWidth, laneHalfWidth);
            transform.position = pos;
        }

        void HandleInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                _dragging = true;
                _lastPointer = Input.mousePosition;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                _dragging = false;
            }

            if (!_dragging || !Input.GetMouseButton(0))
                return;

            Vector2 current = Input.mousePosition;
            float deltaX = current.x - _lastPointer.x;
            _lastPointer = current;
            _targetX = Mathf.Clamp(_targetX + deltaX * horizontalSensitivity, -laneHalfWidth, laneHalfWidth);
        }
    }
}
