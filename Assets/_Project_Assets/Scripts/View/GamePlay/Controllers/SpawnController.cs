using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Scripts._DI_Installers.Signals.Signals;
using Scripts.Data.Units;
using Scripts.Data.Units.Interfaces;
using Scripts.Data.UnitsSpawning.Interfaces;
using Scripts.Services.Bank;
using Scripts.Services.UnitFactory;
using Scripts.Utils;
using Scripts.View.GamePlay.Creep;
using Scripts.View.GamePlay.UnitBehaviour;
using UnityEngine;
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
        private readonly IBankService _bankService;
        private readonly IUnitFactoryService _unitFactoryService;

        private CancellationTokenSource _ct;

        [Inject]
        public SpawnController(IUnitFactoryService unitFactoryService, IEnemyWavesData waveData, PlayerCampMono playerCamp,
            SpawnPointsMono spawnPoints, GameUnitData gameUnitData, SignalBus signalBus, IBankService bankService)
        {
            _unitFactoryService = unitFactoryService;
            _waveData = waveData;
            _playerCamp = playerCamp;
            _spawnPoints = spawnPoints;
            _gameUnitData = gameUnitData;
            _signalBus = signalBus;
            _bankService = bankService;

            _signalBus.Subscribe<EnemyWaveСompleteSignal>(StartSpawn);
            _signalBus.Subscribe<GameRestartSignal>(OnGameRestartSignal);
            _signalBus.Subscribe<GameWinSignal>(OnGameWinOrLose);
            _signalBus.Subscribe<GameLoseSignal>(OnGameWinOrLose);
        }

        public void StartSpawn(EnemyWaveСompleteSignal signal)
        {
            _ct?.Dispose();
            _ct = new CancellationTokenSource();
            
            Spawn(signal).Forget();
        }

        private async UniTask Spawn(EnemyWaveСompleteSignal signal)
        {
            if (signal.WaveNumber < _waveData.WavesData.Count)
            {
                IWaveData wave = _waveData.WavesData[signal.WaveNumber];
                for (int i = 0; i < wave.CreepsMaxAmountPerWave; i++)
                {
                    SpawnEnemy(wave);
                    await UniTask.Delay(TimeSpan.FromSeconds(wave.CreepSpawnDelay), cancellationToken: _ct.Token);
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
                        creep.Init(simpleCreepBehavior, enemyData.MaxHealth, enemyData);
                    
                    break;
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
            _ct?.Cancel();
            _ct?.Dispose();
            
            _spawnPoints.Reset();
            _bankService.Reset();
            
            _unitFactoryService.ReleaseAll();

            Transform projectTransform = ProjectContext.Instance.gameObject.transform;
            for (int i = 0; i < projectTransform.childCount; i++)
                UnityEngine.Object.Destroy(projectTransform.GetChild(i).gameObject);

            StartSpawn(new EnemyWaveСompleteSignal(0));
        }
        
        private void OnGameWinOrLose()
        {
            _ct?.Cancel();
            _ct?.Dispose();
            _ct = null;
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<EnemyWaveСompleteSignal>(StartSpawn);
            _signalBus.TryUnsubscribe<GameRestartSignal>(OnGameRestartSignal);
            _signalBus.TryUnsubscribe<GameWinSignal>(OnGameWinOrLose);
            _signalBus.TryUnsubscribe<GameLoseSignal>(OnGameWinOrLose);
        }
    }
}