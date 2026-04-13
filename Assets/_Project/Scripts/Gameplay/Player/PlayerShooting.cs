using Project.Gameplay.Weapons;
using Project.Infrastructure.Input;
using UnityEngine;

namespace Project.Gameplay.Player
{
    public class PlayerShooting : MonoBehaviour
    {
        [SerializeField] private InputHandler _input;
        [SerializeField] private Bullet _bulletPrefab;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _cooldown = 0.5f;

        private float _timer;

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_input.Shoot && _timer >= _cooldown)
            {
                Shoot();
                _timer = 0f;
            }
        }

        private void Shoot()
        {
            Instantiate(_bulletPrefab, _firePoint.position, transform.rotation);
        }
    }
}