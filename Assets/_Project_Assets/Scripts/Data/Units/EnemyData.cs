using Scripts.Data.Units.Interfaces;
using UnityEngine;

namespace Scripts.Data.Units
{
    [CreateAssetMenu(fileName = "EnemyData", menuName = "ProjectData/EnemyData", order = 0)]
    public class EnemyData : ScriptableObject, IEnemyData
    {
        [field: SerializeField] public float MoveSpeed { get; private set; }
        [field: SerializeField] public int MaxHealth { get; private set; }
        [field: SerializeField] public int AttackPower { get; private set; }
        [field: SerializeField] public int AttackSpeed { get; private set; }
        [field: SerializeField] public GameObject Prefab { get; private set; }
        [field: SerializeField] public int RewardForKill { get; private set; }
    }
}