using UnityEngine;

namespace Scripts.Data.Units.Interfaces
{
    public interface IProjectileData
    {
        float Speed { get; }
        GameObject Prefab { get; }
    }
}