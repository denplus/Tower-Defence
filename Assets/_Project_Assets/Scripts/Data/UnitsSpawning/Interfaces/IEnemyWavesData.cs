using System.Collections.Generic;

namespace Scripts.Data.UnitsSpawning.Interfaces
{
    public interface IEnemyWavesData
    {
        IEnumerable<WaveData> WavesData { get; }
    }
}