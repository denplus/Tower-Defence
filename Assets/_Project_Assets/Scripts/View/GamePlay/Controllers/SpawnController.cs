using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Scripts._DI_Installers.Signals.Signals;
using Scripts.Data.Units;
using Scripts.Data.Units.Interfaces;
using Scripts.Data.UnitsSpawning;
using Scripts.Data.UnitsSpawning.Interfaces;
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
            IWaveData wave = _waveData.WavesData[signal.WaveNumber];
            if (wave != null)
            {
                for (int i = 0; i < wave.CreepsMaxAmountPerWave; i++)
                {
                    SpawnEnemy(wave);
                    await UniTask.Delay(TimeSpan.FromSeconds(wave.CreepSpawnDelay), cancellationToken: _cancellationToken);
                }
            
                _signalBus.TryFire(new EnemyWaveСompleteSignal(signal.WaveNumber + 1));
            }
            else
            {
                _signalBus.TryFire(new GameWinSignal());
            }
        }

        // TODO: refactor, because with enemy types grow this method will also grow
        private void SpawnEnemy(IWaveData wave)
        {
            float chance = UnityEngine.Random.value;
            float acc = 0f;

            foreach (var unitData in wave.WaveUnits)
            {
                acc += unitData.AppearanceChance;
                if (chance < acc)
                {
                    IEnemyData enemyData = _gameUnitData.EnemiesData[unitData.Enemy];
                    SimpleCreepBehavior simpleCreepBehavior = new SimpleCreepBehavior(_playerCamp, _spawnPoints, enemyData);
                    
                    switch (unitData.Enemy)
                    {
                        case Const.Enemy.HeavyCreep:
                        {
                            // for simplicity, I attach the similar behavior for all creeps
                            if (_unitFactoryService.TrySpawnUnit(nameof(Const.Enemy.HeavyCreep), out CreepMono heavyCreep)) 
                                heavyCreep.SetData(simpleCreepBehavior, enemyData.MaxHealth, enemyData);
                        }
                            break;
                        case Const.Enemy.SimpleCreep:
                        default:
                        {
                            if (_unitFactoryService.TrySpawnUnit(nameof(Const.Enemy.SimpleCreep), out CreepMono simpleCreep)) 
                                simpleCreep.SetData(simpleCreepBehavior, enemyData.MaxHealth, enemyData);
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