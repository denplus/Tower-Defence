using AYellowpaper.SerializedCollections;
using Scripts.Utils;
using UnityEngine;

namespace Scripts.Data.Units
{
    [CreateAssetMenu(fileName = "GameUnitsData", menuName = "ProjectData/GameUnitsData", order = 0)]
    public class GameUnitData : ScriptableObject
    {
        [SerializedDictionary("EnemyType", "EnemyData")] public SerializedDictionary<Const.EnemyTypes, EnemyData> EnemiesData;
        [SerializedDictionary("TurretType", "TurretsData")] public SerializedDictionary<Const.TurretTypes, TurretData> TurretsData;
        [SerializedDictionary("ProjectileType", "ProjectileData")] public SerializedDictionary<Const.ProjectileTypes, ProjectileData> ProjectilesData;
    }
}