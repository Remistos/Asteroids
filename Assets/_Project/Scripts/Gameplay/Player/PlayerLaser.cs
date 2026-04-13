using Project.Gameplay.Enemies;
using Project.Infrastructure.Input;
using UnityEngine;

namespace Project.Gameplay.Player
{
    [RequireComponent(typeof(LineRenderer))]
    public class PlayerLaser : MonoBehaviour
    {
        [SerializeField] private InputHandler _input;

        [SerializeField] private float _range = 100f;

        [SerializeField] private int _maxCharges = 3;
        [SerializeField] private float _rechargeTime = 5f;

        [SerializeField] private float _laserDuration = 1.5f;

        private int _charges;
        private float _cooldownTimer;

        private bool _isFiring;
        private float _laserTimer;

        private LineRenderer _line;

        public int Charges => _charges;
        public float Cooldown => _cooldownTimer;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
        }

        private void Start()
        {
            _charges = _maxCharges;
            _line.enabled = false;
        }

        private void Update()
        {
            HandleInput();
            HandleLaser();
            HandleRecharge();
        }

        private void HandleInput()
        {
            if (_input.Laser && _charges > 0 && !_isFiring)
            {
                _charges--;
                _isFiring = true;
                _laserTimer = 0f;

                _cooldownTimer = _rechargeTime;
            }
        }

        private void HandleLaser()
        {
            if (!_isFiring)
                return;

            _laserTimer += Time.deltaTime;

            FireLaser();

            if (_laserTimer >= _laserDuration)
            {
                _isFiring = false;
                _line.enabled = false;
            }
        }

        private void HandleRecharge()
        {
            if (_charges >= _maxCharges)
                return;

            _cooldownTimer -= Time.deltaTime;

            if (_cooldownTimer <= 0f)
            {
                _charges++;
                _cooldownTimer = _rechargeTime;
            }
        }

        private void FireLaser()
        {

            _line.enabled = true;

            Vector3 start = transform.position;
            Vector3 end = transform.position + transform.up * _range;


            _line.SetPosition(0, start);
            _line.SetPosition(1, end);

            RaycastHit2D[] hits = Physics2D.RaycastAll(start, transform.up, _range);

            foreach (var hit in hits)
            {
                if (hit.collider.TryGetComponent(out Asteroid asteroid))
                {
                    asteroid.DestroySelf();
                }

                if (hit.collider.TryGetComponent(out UFO ufo))
                {
                    ufo.DestroySelf();
                }
            }
        }
    }
}