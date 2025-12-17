using Scripts.Data.Units.Interfaces;
using UnityEngine;

namespace Scripts.Data.Units
{
    [CreateAssetMenu(fileName = "UnitData", menuName = "ProjectData/UnitData", order = 0)]
    public class UnitData : ScriptableObject, IUnitData
    {
        [field: SerializeField] public float Speed { get; private set; }
        [field: SerializeField] public int Health { get; private set; }
        [field: SerializeField] public int AttackPower { get; private set; }
    }
}