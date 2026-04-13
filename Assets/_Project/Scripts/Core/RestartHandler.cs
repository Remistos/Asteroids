using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.UI
{
    public class RestartHandler : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(0);
            }
        }
    }
}