using Project.Gameplay.Enemies;
using Project.Infrastructure.Input;
using UnityEngine;

namespace Project.Gameplay.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerShip : MonoBehaviour
    {
        [SerializeField] private float _thrustForce = 5f;
        [SerializeField] private float _rotationSpeed = 200f;
        [SerializeField] private InputHandler _input;
        [SerializeField] private GameStateController _gameState;

        private Rigidbody2D _rigidbody;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Asteroid _) ||
                other.TryGetComponent(out UFO _))
            {
                _gameState.TriggerGameOver();
            }
        }
        public Vector2 Velocity => _rigidbody.linearVelocity;
        public float Angle => transform.eulerAngles.z;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            Rotate();
            Move();
        }

        private void Rotate()
        {
            float rotation = -_input.Rotate;
            transform.Rotate(0f, 0f, rotation * _rotationSpeed * Time.deltaTime);
        }

        private void Move()
        {
            if (_input.Move > 0f)
            {
                _rigidbody.AddForce(transform.up * _thrustForce);
            }
        }
    }
}