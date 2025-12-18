using System;
using System.Collections.Generic;
using Scripts.Data.UnitsSpawning.Interfaces;
using Scripts.Utils;
using UnityEngine;

namespace Scripts.Data.UnitsSpawning
{
    [CreateAssetMenu(fileName = "WaveData", menuName = "ProjectData/WaveData", order = 0)]
    public class WaveData : ScriptableObject, IWaveData
    {
        [field: SerializeField] public int CreepsMaxAmountPerWave { get; private set; }
        [field: SerializeField] public int CreepSpawnDelay { get; private set; }
        [field: SerializeField] public List<WaveUnitData> WaveUnits { get; private set; }

        [Serializable]
        public class WaveUnitData
        {
            public Const.EnemyTypes EnemyType;
            [Range(0, 1)] public float AppearanceChance;
        }
    }
}