using Scripts.Data.UnitsSpawning.Interfaces;
using Scripts.Services.GameUnitsTypes;
using Scripts.View.GamePlay.Creep;
using Scripts.View.GamePlay.UnitBehaviour;
using Scripts.View.GamePlay.UnitFactory;
using Zenject;

namespace Scripts.View.GamePlay.Controllers
{
    public class SpawnController
    {
        private readonly IEnemyWavesData _waveData;
        private readonly IUnitFactoryService _unitFactoryService;

        [Inject]
        public SpawnController(IUnitFactoryService unitFactoryService, IEnemyWavesData waveData)
        {
            _unitFactoryService = unitFactoryService;
            _waveData = waveData;
        }

        public void Spawn()
        {
            CreepMono simpleCreep = _unitFactoryService.TryGetUnit<CreepMono>(typeof(SimpleCreep));
            simpleCreep.SetBehavior(new SimpleCreepBehavior());
            
            CreepMono heavyCreep = _unitFactoryService.TryGetUnit<CreepMono>(typeof(HeavyCreep));
            heavyCreep.SetBehavior(new SimpleCreepBehavior()); // for simplicity attach the same behaviour for creeps, but you can set HeavyCreepBehavior here 
        }
    }
}