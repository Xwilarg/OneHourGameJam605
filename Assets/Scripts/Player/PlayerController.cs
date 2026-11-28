using UnityEngine;
using UnityEngine.InputSystem;

namespace OneHourJam.Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private float _speed;

        private Vector2 _mov;

        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            _rb.linearVelocity = _mov * _speed;
        }

        public void OnMove(InputAction.CallbackContext value)
        {
            _mov = value.ReadValue<Vector2>();
        }
    }
}
