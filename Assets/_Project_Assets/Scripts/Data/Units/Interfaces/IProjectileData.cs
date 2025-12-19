using UnityEngine;

namespace Scripts.Data.Units.Interfaces
{
    public interface IProjectileData
    {
        int DamagePower { get; }
        float Speed { get; }
        GameObject Prefab { get; }
    }
}