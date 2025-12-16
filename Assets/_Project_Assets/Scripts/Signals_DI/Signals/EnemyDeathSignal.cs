using Scripts.GamePlay;

namespace Scripts.Signals_DI.Signals
{
    public class EnemyDeathSignal 
    {
        public EnemyDeathSignal(EnemyController enemy)
        {
            enemy.Collider.enabled = false;
            enemy.Control.enabled = false;
            
            if (enemy.Audio && enemy.ouch)
                enemy.Audio.PlayOneShot(enemy.ouch);
            
            enemy.gameObject.SetActive(false);
        }
    }
}