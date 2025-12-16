using Scripts.GamePlay.Player;
using UnityEngine;

namespace Scripts.GamePlay
{
    public class DeathZone : MonoBehaviour
    {
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.gameObject && col.gameObject.TryGetComponent(out PlayerController playerController))
            {
                playerController.PlayerHit();
            }
        }
    }
}