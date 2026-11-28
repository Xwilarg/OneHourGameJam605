using OneHourJam.Reward;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

namespace OneHourJam.Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private float _speed, _maxSpeed;

        [SerializeField]
        private GameObject _renderer;

        private Vector2 _mov;

        private Rigidbody2D _rb;

        private int _moneyCarried;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (!TimerManager.Instance.CanPlay || RewardManager.Instance.DidWin)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            var sum = _rb.linearVelocity + (_mov * _speed);
            _rb.linearVelocity = sum.normalized * Mathf.Clamp(sum.magnitude, -_maxSpeed, _maxSpeed);

            if (_mov.magnitude > 0f)
            {
                // https://discussions.unity.com/t/lookat-2d-equivalent/88118/12
                transform.right = _mov;
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Money"))
            {
                _moneyCarried += collision.GetComponent<Money>().Value;
                Destroy(collision.gameObject);
            }
            if (collision.CompareTag("Nest"))
            {
                RewardManager.Instance.Money += _moneyCarried;
                _moneyCarried = 0;
            }
        }

        public void OnMove(InputAction.CallbackContext value)
        {
            _mov = value.ReadValue<Vector2>();
        }
    }
}
