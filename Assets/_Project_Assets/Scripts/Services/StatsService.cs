using System;
using Scripts.Data.Saves;
using Scripts.Services.Interfaces;
using Scripts.Signals_DI.Signals;
using Zenject;

namespace Scripts.Services
{
    public class StatsService : IStatsService, IDisposable
    {
        private readonly SignalBus _signalBus;

        public int LivesUsed { get; private set; }
        public int DistancePassed { get; private set; }
        public int DiamondsCollected { get; private set; }
        
        public StatsService(IPersistentService persistentService, SignalBus signalBus)
        {
            _signalBus = signalBus;

            SavePlayerStatsData playerStatsData = persistentService.Load<SavePlayerStatsData>();
            LivesUsed = playerStatsData?.Lives ?? 0;
            DistancePassed = playerStatsData?.Distance ?? 0;
            DiamondsCollected = playerStatsData?.Diamonds ?? 0;

            _signalBus.Subscribe<PlayerDiamondsCollectSignal>(OnPlayerDiamondsCollectSignal);
            _signalBus.Subscribe<PlayerHealthChangeSignal>(OnPlayerHealthChangeSignal);
            _signalBus.Subscribe<PlayerDistanceChangeSignal>(OnPlayerDistanceChangeSignal);
        }

        private void OnPlayerDistanceChangeSignal(PlayerDistanceChangeSignal signal)
        {
            if (DistancePassed <= signal.Distance)
                DistancePassed = signal.Distance;
        }

        private void OnPlayerHealthChangeSignal(PlayerHealthChangeSignal signal) =>
            LivesUsed++;

        private void OnPlayerDiamondsCollectSignal(PlayerDiamondsCollectSignal signal) =>
            DiamondsCollected++;

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<PlayerDiamondsCollectSignal>(OnPlayerDiamondsCollectSignal);
            _signalBus.TryUnsubscribe<PlayerHealthChangeSignal>(OnPlayerHealthChangeSignal);
            _signalBus.TryUnsubscribe<PlayerDistanceChangeSignal>(OnPlayerDistanceChangeSignal);
        }
    }
}