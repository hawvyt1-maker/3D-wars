using UnityEngine;

namespace LastWarRunner
{
    public class PlayerMover : MonoBehaviour
    {
        [SerializeField] float forwardSpeed = 8f;
        [SerializeField] float laneHalfWidth = 4.2f;
        [SerializeField] float horizontalSensitivity = 0.02f;
        [SerializeField] float horizontalSmooth = 12f;

        float _targetX;
        bool _dragging;
        Vector2 _lastPointer;

        public bool CanMove { get; set; }

        public void ApplyUpgrades()
        {
            forwardSpeed = PlayerProgress.MoveSpeed;
        }

        void Update()
        {
            if (!CanMove)
                return;

            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
                return;

            HandleInput();

            float nextX = Mathf.Lerp(transform.position.x, _targetX, Time.deltaTime * horizontalSmooth);
            nextX = Mathf.Clamp(nextX, -laneHalfWidth, laneHalfWidth);

            Vector3 pos = transform.position;
            pos.x = nextX;
            pos.z += forwardSpeed * Time.deltaTime;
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

        public void SetLaneHalfWidth(float width)
        {
            laneHalfWidth = width;
            _targetX = Mathf.Clamp(_targetX, -laneHalfWidth, laneHalfWidth);
        }
    }
}
