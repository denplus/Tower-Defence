using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Scripts._DI_Installers.Signals.Signals;
using Scripts.Data.Units;
using Scripts.Data.Units.Interfaces;
using Scripts.Data.UnitsSpawning.Interfaces;
using Scripts.Services.SceneManagement;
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
        private readonly ISceneService _sceneService;
        private readonly IUnitFactoryService _unitFactoryService;

        private CancellationToken _cancellationToken;

        [Inject]
        public SpawnController(IUnitFactoryService unitFactoryService, IEnemyWavesData waveData, PlayerCampMono playerCamp,
            SpawnPointsMono spawnPoints, GameUnitData gameUnitData, SignalBus signalBus, ISceneService sceneService)
        {
            _unitFactoryService = unitFactoryService;
            _waveData = waveData;
            _playerCamp = playerCamp;
            _spawnPoints = spawnPoints;
            _gameUnitData = gameUnitData;
            _signalBus = signalBus;
            _sceneService = sceneService;

            _signalBus.Subscribe<EnemyWaveСompleteSignal>(StartSpawn);
            _signalBus.Subscribe<GameRestartSignal>(OnGameRestartSignal);
        }

        public void StartSpawn(EnemyWaveСompleteSignal signal) => 
            Spawn(signal).Forget();

        public void SetCancellationToken(CancellationToken destroyCancellationToken) =>
            _cancellationToken = destroyCancellationToken;

        private async UniTask Spawn(EnemyWaveСompleteSignal signal)
        {
            if (signal.WaveNumber < _waveData.WavesData.Count)
            {
                IWaveData wave = _waveData.WavesData[signal.WaveNumber];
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
                    string enemyType = GetEnemyType(unitData.Enemy);
                    
                    // for simplicity, I attach the similar behavior for all creeps
                    if (_unitFactoryService.TrySpawnUnit(enemyType, out CreepMono creep)) 
                        creep.SetData(simpleCreepBehavior, enemyData.MaxHealth, enemyData);
                }
            }
        }

        private string GetEnemyType(Const.Enemy enemy)
        {
            return enemy switch
            {
                Const.Enemy.HeavyCreep => nameof(Const.Enemy.HeavyCreep),
                _ => nameof(Const.Enemy.SimpleCreep)
            };
        }

        private void OnGameRestartSignal(GameRestartSignal _)
        {
            
        }


        public void Dispose()
        {
            _signalBus.TryUnsubscribe<EnemyWaveСompleteSignal>(StartSpawn);
            _signalBus.TryUnsubscribe<GameRestartSignal>(OnGameRestartSignal);
        }
    }
}