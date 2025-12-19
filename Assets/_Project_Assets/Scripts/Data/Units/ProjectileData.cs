using Scripts.Data.Units.Interfaces;
using UnityEngine;

namespace Scripts.Data.Units
{
    [CreateAssetMenu(fileName = "ProjectileData", menuName = "ProjectData/ProjectileData", order = 0)]
    public class ProjectileData : ScriptableObject, IProjectileData
    {
        [field: SerializeField] public float DamagePower { get; private set; }
        [field: SerializeField] public float Speed { get; private set; }
        [field: SerializeField] public GameObject Prefab { get; private set; }
    }
}