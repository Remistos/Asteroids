using Project.Gameplay;
using TMPro;
using UnityEngine;

namespace Project.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameStateController _gameState;
        [SerializeField] private TMP_Text _text;

        private void Start()
        {
            _text.gameObject.SetActive(false);
            _gameState.GameOverOccurred += Show;
        }

        private void Show()
        {
            _text.gameObject.SetActive(true);
            _text.text = "GAME OVER\nPress R to Restart";
        }
    }
}