using Project.Gameplay.Enemies;
using UnityEngine;

namespace Project.Gameplay.Weapons
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float _speed = 10f;
        [SerializeField] private float _lifetime = 2f;

        private Rigidbody2D _rigidbody;
        private float _timer;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            _rigidbody.linearVelocity = transform.up * _speed;
        }

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer >= _lifetime)
                Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Asteroid asteroid))
            {
                asteroid.DestroySelf();
                Destroy(gameObject);
            }

            if (other.TryGetComponent(out UFO ufo))
            {
                ufo.DestroySelf();
                Destroy(gameObject);
            }
        }
    }
}