using Project.Gameplay.Player;
using TMPro;
using UnityEngine;

namespace Project.UI
{
    public class UIController : MonoBehaviour
    {
        [SerializeField] private PlayerShip _player;
        [SerializeField] private PlayerLaser _laser;
        [SerializeField] private TMP_Text _text;
       
        private void Update()
        {
            Vector3 pos = _player.transform.position;
            _text.text =
               $"Pos: ({pos.x:F1}, {pos.y:F1})\n" +
                $"Angle: {_player.Angle:F1}\n" +
                $"Speed: {_player.Velocity.magnitude:F1}\n" +
                $"Laser: {_laser.Charges}\n" +
                $"Cooldown: {_laser.Cooldown:F1}";
        }
    }
}