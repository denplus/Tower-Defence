using UnityEngine;

namespace Scripts.Data.Units.Interfaces
{
    public interface IEnemyData
    {
        float Speed { get; }
        int Health { get; }
        int AttackPower { get; }
        GameObject Prefab { get; }
        int RewardForKill { get; }
    }
}