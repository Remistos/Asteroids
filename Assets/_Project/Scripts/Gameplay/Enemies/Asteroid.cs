using UnityEngine;

namespace Project.Gameplay.Enemies
{
    public class Asteroid : MonoBehaviour
    {
        [SerializeField] private int _size = 3;
        [SerializeField] private Asteroid _smallerPrefab;
        [SerializeField] private float _speed = 2f;

        private Rigidbody2D _rigidbody;
        public void DestroySelf()
        {
            Split();
            Destroy(gameObject);
        }

        private void Split()
        {
            if (_size <= 1) return;

            for (int i = 0; i < 2; i++)
            {
                Asteroid asteroid = Instantiate(_smallerPrefab, transform.position, Quaternion.identity);
                asteroid.SetSize(_size - 1);
            }
        }

        public void SetSize(int size)
        {
            _size = size;
            _speed += 1f;
        }
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            Vector2 direction = Random.insideUnitCircle.normalized;
            _rigidbody.linearVelocity = direction * _speed;
            if (direction == Vector2.zero)
                direction = Vector2.up;
        }
       
    }
}