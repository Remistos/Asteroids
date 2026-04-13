using System;
using UnityEngine;

namespace Project.Gameplay
{
    public class GameStateController : MonoBehaviour
    {
        public event Action GameOverOccurred;
        public bool IsGameOver { get; private set; }
        public void TriggerGameOver()
        {
            IsGameOver = true;
            Time.timeScale = 0f;
            GameOverOccurred?.Invoke();
        }
    }
}