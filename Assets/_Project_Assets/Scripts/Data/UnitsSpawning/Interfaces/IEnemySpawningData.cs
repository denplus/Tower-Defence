using System.Collections.Generic;

namespace Scripts.Data.UnitsSpawning.Interfaces
{
    public interface IEnemySpawningData
    {
        IEnumerable<WaveData> WavesData { get; }
    }
}