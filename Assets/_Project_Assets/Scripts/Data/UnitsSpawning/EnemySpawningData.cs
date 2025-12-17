using System.Collections.Generic;
using Scripts.Data.UnitsSpawning.Interfaces;
using UnityEngine;

namespace Scripts.Data.UnitsSpawning
{
    [CreateAssetMenu(fileName = "EnemyWavesData", menuName = "ProjectData/EnemyWavesData", order = 0)]
    public class EnemySpawningData : ScriptableObject, IEnemySpawningData
    {
        [SerializeField] private List<WaveData> _wavesData;

        public IEnumerable<WaveData> WavesData => _wavesData;
    }
}