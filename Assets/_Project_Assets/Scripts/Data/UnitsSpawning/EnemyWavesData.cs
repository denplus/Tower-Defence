using System.Collections.Generic;
using Scripts.Data.UnitsSpawning.Interfaces;
using UnityEngine;

namespace Scripts.Data.UnitsSpawning
{
    [CreateAssetMenu(fileName = "EnemyWavesData", menuName = "ProjectData/EnemyWavesData", order = 0)]
    public class EnemyWavesData : ScriptableObject, IEnemyWavesData
    {
        [field: SerializeField] public List<WaveData> WavesData { get; private set; }
    }
}