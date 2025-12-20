using Scripts.Data.Units.Interfaces;
using UnityEngine;

namespace Scripts.Data.Units
{
    [CreateAssetMenu(fileName = "TurretData", menuName = "ProjectData/TurretData", order = 0)]
    public class TurretData : ScriptableObject, ITurretData
    {
        [field: SerializeField] public ProjectileData ProjectileData { get; private set; }
        [field: SerializeField] public GameObject Prefab { get; private set; }
        [field: SerializeField] public int BuildCost { get; private set; }
        [field: SerializeField] public float AttackDelay { get; private set; }
        [field: SerializeField] public int AttackRadius { get; private set; }
    }
}