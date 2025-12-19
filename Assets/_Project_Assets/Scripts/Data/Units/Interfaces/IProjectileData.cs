using UnityEngine;

namespace Scripts.Data.Units.Interfaces
{
    public interface IProjectileData
    {
        float DamagePower { get; }
        float Speed { get; }
        GameObject Prefab { get; }
    }
}