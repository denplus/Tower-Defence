using UnityEngine;

namespace Scripts.Data.Units.Interfaces
{
    public interface ITurretData
    {
        ProjectileData ProjectileData { get; }
        GameObject Prefab { get; }
        int BuildCost { get; }
    }
}