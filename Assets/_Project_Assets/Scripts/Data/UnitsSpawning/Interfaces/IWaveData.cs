using System.Collections.Generic;

namespace Scripts.Data.UnitsSpawning.Interfaces
{
    public interface IWaveData
    {
        int CreepsMaxAmountPerWave { get;  }
        int CreepSpawnDelay { get;  }
        List<WaveData.WaveUnitData> WaveUnits { get;  }
    }
}