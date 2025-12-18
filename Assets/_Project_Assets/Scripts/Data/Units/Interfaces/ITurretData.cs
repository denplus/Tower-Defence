using UnityEngine;

namespace Scripts.Data.Units.Interfaces
{
    public interface ITurretData
    {
        int AttackPower { get; }
        GameObject Prefab { get; }
    }
}