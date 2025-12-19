namespace Scripts._DI_Installers.Signals.Signals
{
    public class EnemyWaveСompleteSignal
    {
        public int WaveNumber { get; private set; }

        public EnemyWaveСompleteSignal(int waveNumber)
        {
            WaveNumber = waveNumber;
        }
    }
}