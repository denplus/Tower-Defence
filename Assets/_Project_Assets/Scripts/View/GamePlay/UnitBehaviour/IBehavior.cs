using Scripts.Utils;

namespace Scripts.View.GamePlay.UnitBehaviour
{
    public interface IBehavior<in TView>
    {
        Const.Enemy EnemyType { get; }
        void OnSpawn(TView view);
        void Tick(TView view, float dt);
        void OnDespawn(TView view);
    }
}