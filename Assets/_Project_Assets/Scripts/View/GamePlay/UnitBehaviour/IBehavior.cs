using Scripts.Utils;
using Scripts.View.Ability;

namespace Scripts.View.GamePlay.UnitBehaviour
{
    public interface IBehavior<in TView>
    {
        Const.Enemy EnemyType { get; }
        void OnSpawn(TView view);
        void Tick(TView view, float dt);
        void OnDespawn(TView view);
        void CastEffect(SlowDownAbility slowDownAbility);
    }
}