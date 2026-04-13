using UnityEngine;

namespace Project.Infrastructure.Input
{
    public class InputHandler : MonoBehaviour
    {
        public float Move => UnityEngine.Input.GetAxis("Vertical");
        public float Rotate => UnityEngine.Input.GetAxis("Horizontal");
        public bool Shoot => UnityEngine.Input.GetMouseButton(0);
        public bool Laser => UnityEngine.Input.GetKeyDown(KeyCode.LeftShift);
    }
}