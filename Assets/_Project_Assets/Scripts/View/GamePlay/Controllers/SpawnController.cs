using System;
using System.Threading;
using Cysharp.Threading.Tasks;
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
    public class SpawnController
    {
        private readonly IEnemyWavesData _waveData;
        private readonly PlayerCampMono _playerCamp;
        private readonly SpawnPointsMono _spawnPoints;
        private readonly GameUnitData _gameUnitData;
        private readonly IUnitFactoryService _unitFactoryService;

        [Inject]
        public SpawnController(IUnitFactoryService unitFactoryService, IEnemyWavesData waveData, PlayerCampMono playerCamp,
            SpawnPointsMono spawnPoints, GameUnitData gameUnitData)
        {
            _unitFactoryService = unitFactoryService;
            _waveData = waveData;
            _playerCamp = playerCamp;
            _spawnPoints = spawnPoints;
            _gameUnitData = gameUnitData;
        }

        public async UniTask Spawn(CancellationToken destroyCancellationToken)
        {
            foreach (WaveData wave in _waveData.WavesData)
            {
                for (int i = 0; i < wave.CreepsMaxAmountPerWave; i++)
                {
                    SpawnEnemy(wave);
                    await UniTask.Delay(TimeSpan.FromSeconds(wave.CreepSpawnDelay), cancellationToken: destroyCancellationToken);
                }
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
                if (!(chance < acc))
                    continue;

                // for simplicity, I attach the similar behavior for all creeps, but you can set HeavyCreepBehavior 
                SimpleCreepBehavior simpleCreepBehavior = new SimpleCreepBehavior(_playerCamp, _spawnPoints, _gameUnitData.EnemiesData[unitData.EnemyType]);
                switch (unitData.EnemyType)
                {
                    case Const.EnemyTypes.HeavyCreep:
                    {
                        if (_unitFactoryService.TryGetUnit(typeof(HeavyCreep), out CreepMono heavyCreep))
                            heavyCreep.SetBehavior(simpleCreepBehavior);
                    }
                        break;
                    case Const.EnemyTypes.SimpleCreep:
                    default:
                    {
                        if (_unitFactoryService.TryGetUnit(typeof(SimpleCreep), out CreepMono simpleCreep))
                            simpleCreep.SetBehavior(simpleCreepBehavior);
                    }
                        break;
                }

                break;
            }
        }
    }
}