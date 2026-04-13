using UnityEngine;

namespace Project.Gameplay
{
    public class ScreenWrap : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        private void Awake()
        {
            if (_camera == null)
                _camera = Camera.main;
        }

        private void Update()
        {
            Vector3 viewportPosition = _camera.WorldToViewportPoint(transform.position);

            if (viewportPosition.x > 1f) viewportPosition.x = 0f;
            else if (viewportPosition.x < 0f) viewportPosition.x = 1f;

            if (viewportPosition.y > 1f) viewportPosition.y = 0f;
            else if (viewportPosition.y < 0f) viewportPosition.y = 1f;

            transform.position = _camera.ViewportToWorldPoint(viewportPosition);
        }
    }
}