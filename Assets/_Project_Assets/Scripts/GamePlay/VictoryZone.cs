using Scripts.GamePlay.Player;
using UnityEngine;

namespace Scripts.GamePlay
{
    public class VictoryZone : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.gameObject && col.gameObject.TryGetComponent(out PlayerController playerController))
            {
                playerController.PlayWin();
            }
        }
    }
}