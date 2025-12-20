using Scripts.Utils;
using Scripts.View.Ability;
using Scripts.View.GamePlay.Creep;

namespace Scripts.View.GamePlay.UnitBehaviour
{
    // Here we can change behavior for heavy creep 
    public class HeavyCreepBehavior : IBehavior<CreepMono>
    {
        public Const.Enemy EnemyType => Const.Enemy.HeavyCreep;

        public void OnSpawn(CreepMono view)
        {
        }

        public void Tick(CreepMono view, float dt)
        {
        }

        public void OnDespawn(CreepMono view)
        {
        }

        public void CastEffect(SlowDownAbility slowDownAbility)
        {
        }
    }
}
