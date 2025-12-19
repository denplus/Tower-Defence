using AYellowpaper.SerializedCollections;
using Scripts.Data.Units.Interfaces;
using Scripts.Utils;
using UnityEngine;

namespace Scripts.Data.Units
{
    [CreateAssetMenu(fileName = "GameUnitsData", menuName = "ProjectData/GameUnitsData", order = 0)]
    public class GameUnitData : ScriptableObject
    {
        [SerializedDictionary("EnemyType", "EnemyData")] public SerializedDictionary<Const.Enemy, EnemyData> EnemiesData;
        [SerializedDictionary("TurretType", "TurretsData")] public SerializedDictionary<Const.Turret, TurretData> TurretsData;
        [SerializedDictionary("ProjectileType", "ProjectileData")] public SerializedDictionary<Const.Projectile, ProjectileData> ProjectilesData;
    }
}