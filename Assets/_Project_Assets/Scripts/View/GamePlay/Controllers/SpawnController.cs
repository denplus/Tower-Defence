using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Scripts._DI_Installers.Signals.Signals;
using Scripts.Data.Units;
using Scripts.Data.UnitsSpawning;
using Scripts.Data.UnitsSpawning.Interfaces;
using Scripts.Services.GameUnitsTypes;
using Scripts.Utils;
using Scripts.View.GamePlay.Creep;
using Scripts.View.GamePlay.UnitBehaviour;
using Scripts.View.GamePlay.UnitFactory;
using Zenject;

namespace Scripts.View.GamePlay.Controllers
{
    public class SpawnController : IDisposable
    {
        private readonly IEnemyWavesData _waveData;
        private readonly PlayerCampMono _playerCamp;
        private readonly SpawnPointsMono _spawnPoints;
        private readonly GameUnitData _gameUnitData;
        private readonly SignalBus _signalBus;
        private readonly IUnitFactoryService _unitFactoryService;

        private CancellationToken _cancellationToken;

        [Inject]
        public SpawnController(IUnitFactoryService unitFactoryService, IEnemyWavesData waveData, PlayerCampMono playerCamp,
            SpawnPointsMono spawnPoints, GameUnitData gameUnitData, SignalBus signalBus)
        {
            _unitFactoryService = unitFactoryService;
            _waveData = waveData;
            _playerCamp = playerCamp;
            _spawnPoints = spawnPoints;
            _gameUnitData = gameUnitData;
            _signalBus = signalBus;

            _signalBus.Subscribe<EnemyWaveСompleteSignal>(StartSpawn);
        }

        public void StartSpawn(EnemyWaveСompleteSignal signal) => 
            Spawn(signal).Forget();

        public void SetCancellationToken(CancellationToken destroyCancellationToken) =>
            _cancellationToken = destroyCancellationToken;

        private async UniTask Spawn(EnemyWaveСompleteSignal signal)
        {
            WaveData wave = _waveData.WavesData[signal.WaveNumber];
            for (int i = 0; i < wave.CreepsMaxAmountPerWave; i++)
            {
                SpawnEnemy(wave);
                await UniTask.Delay(TimeSpan.FromSeconds(wave.CreepSpawnDelay), cancellationToken: _cancellationToken);
            }
        }

        // TODO: refactor, because with enemy types grow this method will also grow
        private void SpawnEnemy(WaveData wave)
        {
            float chance = UnityEngine.Random.value;
            float acc = 0f;

            foreach (var unitData in wave.WaveUnits)
            {
                acc += unitData.AppearanceChance;
                if (chance < acc)
                {
                    SimpleCreepBehavior simpleCreepBehavior = new SimpleCreepBehavior(_playerCamp, _spawnPoints, _gameUnitData.EnemiesData[unitData.EnemyType]);
                    switch (unitData.EnemyType)
                    {
                        case Const.EnemyTypes.HeavyCreep:
                        {
                            // for simplicity, I attach the similar behavior for all creeps, but you can set HeavyCreepBehavior 
                            if (_unitFactoryService.TrySpawnUnit(typeof(HeavyCreep), out CreepMono heavyCreep))
                                heavyCreep.SetBehavior(simpleCreepBehavior);
                        }
                            break;
                        case Const.EnemyTypes.SimpleCreep:
                        default:
                        {
                            if (_unitFactoryService.TrySpawnUnit(typeof(SimpleCreep), out CreepMono simpleCreep))
                                simpleCreep.SetBehavior(simpleCreepBehavior);
                        }
                            break;
                    }

                    break;
                }
            }
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<EnemyWaveСompleteSignal>(StartSpawn);
        }
    }
}