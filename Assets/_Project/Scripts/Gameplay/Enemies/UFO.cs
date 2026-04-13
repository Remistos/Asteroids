using UnityEngine;
using static UnityEditor.PlayerSettings;

namespace Project.Gameplay.Enemies
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class UFO : MonoBehaviour
    {
        [SerializeField] private float _speed = 3f;

        private Transform _target;
        private Rigidbody2D _rigidbody;
        
        public void Construct(Transform target)
        {
            _target = target;
        }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            if (_target == null)
                return;

            Vector2 direction = (_target.position - transform.position).normalized;

            _rigidbody.linearVelocity = direction * _speed;
        }

        public void DestroySelf()
        {
            Destroy(gameObject);
        }
    }
}
