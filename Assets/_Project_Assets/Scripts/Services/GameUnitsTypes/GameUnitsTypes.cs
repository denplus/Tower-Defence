using Scripts.Utils;

namespace Scripts.Services.GameUnitsTypes
{
    public abstract class BaseEnemy
    {
        public abstract Const.EnemyTypes EnemyTypes { get; }
    }
    
    public class SimpleCreep : BaseEnemy
    {
        public override Const.EnemyTypes EnemyTypes => Const.EnemyTypes.SimpleCreep;
    }
    
    public class HeavyCreep : BaseEnemy
    {
        public override Const.EnemyTypes EnemyTypes => Const.EnemyTypes.HeavyCreep;
    }
}