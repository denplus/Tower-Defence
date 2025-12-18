using System.Collections.Generic;

namespace Scripts.Data.UnitsSpawning.Interfaces
{
    public interface IEnemyWavesData
    {
        List<WaveData> WavesData { get; }
    }
}