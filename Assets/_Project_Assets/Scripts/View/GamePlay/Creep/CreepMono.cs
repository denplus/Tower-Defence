using Scripts.Data.Units.Interfaces;
using Scripts.Services.Bank;
using Scripts.Services.UnitFactory;
using Scripts.View.Ability;
using Scripts.View.GamePlay.Health;
using Scripts.View.GamePlay.UnitBehaviour;
using UnityEngine;
using Zenject;

namespace Scripts.View.GamePlay.Creep
{
    [RequireComponent(typeof(HealthUnitComponent))]
    public class CreepMono : MonoBehaviour, IDamageable
    {
        [SerializeField] private HealthUnitComponent _healthUnit;

        [Inject] private IUnitFactoryService _unitFactoryService;
        [Inject] private IBankService _bankService;

        private IBehavior<CreepMono> _behavior;
        private IEnemyData _enemyData;
        private bool _releaseRequested;
        
        void OnEnable() =>
            _releaseRequested = false;

        public void TakeDamage(int damage)
        {
            if (_healthUnit.TryReduceHealth(damage))
            {
                _bankService.AddBalance(_enemyData.RewardForKill);
                TryRelease();
            }
        }

        public void SlowDownEffect(SlowDownAbility slowDownAbility) =>
            _behavior.CastEffect(slowDownAbility);

        public void SetData(IBehavior<CreepMono> behavior, int maxHealth, IEnemyData enemyData)
        {
            _enemyData = enemyData;

            _behavior = behavior;
            _behavior.OnSpawn(this);

            _healthUnit.Init(maxHealth);
        }

        private void Update() =>
            _behavior?.Tick(this, Time.deltaTime);
        
        private void TryRelease()
        {
            if (_releaseRequested)
                return;

            _releaseRequested = true;
            if (_unitFactoryService != null && _behavior != null)
                _unitFactoryService.TryRelease(_behavior.EnemyType.ToString(), gameObject);
        }

        private void OnDisable()
        {
            _behavior?.OnDespawn(this);
            TryRelease();
        }
    }
}