using Project.Gameplay.Enemies;
using UnityEngine;

namespace Project.Gameplay.Spawning
{
    public class AsteroidSpawner : MonoBehaviour
    {
        [SerializeField] private Asteroid _prefab;
        [SerializeField] private float _spawnDelay = 3f;

        private float _timer;

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer >= _spawnDelay)
            {
                Spawn();
                _timer = 0f;
            }
        }

        private Vector2 GetSpawnPosition()
        {
            Vector2 viewportPosition = Vector2.zero;

            float side = Random.value;

            if (side < 0.25f) viewportPosition = new Vector2(0f, Random.value);      
            else if (side < 0.5f) viewportPosition = new Vector2(1f, Random.value);  
            else if (side < 0.75f) viewportPosition = new Vector2(Random.value, 0f); 
            else viewportPosition = new Vector2(Random.value, 1f);                   

            return Camera.main.ViewportToWorldPoint(viewportPosition);
        }
        private void Spawn()
        {
            Vector2 pos = GetSpawnPosition();
            Instantiate(_prefab, pos, Quaternion.identity);
        }
    }
}