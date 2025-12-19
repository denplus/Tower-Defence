using UnityEngine;

namespace Scripts.Data.Units.Interfaces
{
    public interface IEnemyData
    {
        float MoveSpeed { get; }
        int MaxHealth { get; }
        int AttackPower { get; }
        int AttackSpeed { get; }
        GameObject Prefab { get; }
        int RewardForKill { get; }
    }
}