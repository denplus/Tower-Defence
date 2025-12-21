using Scripts._DI_Installers.Signals.Signals;
using Scripts.Data.Units;
using Scripts.Services.UnitFactory;
using Scripts.Utils;
using Scripts.View.GamePlay.Attack;
using Scripts.View.GamePlay.Health;
using UnityEngine;
using Zenject;

namespace Scripts.View.GamePlay
{
    [RequireComponent(typeof(HealthUnitComponent), typeof(AttackUnitComponent))]
    public class PlayerCampMono : MonoBehaviour, IDamageable
    {
        [SerializeField] private HealthUnitComponent _healthUnit;
        [SerializeField] private AttackUnitComponent _attackUnit;

        [Inject] private GameUnitData _gameUnitData;
        [Inject] private IUnitFactoryService _unitFactoryService;
        [Inject] private SignalBus _signalBus;

        private const int AttackRadius = 12; // TODO: Move "magic number" to configs
        private const int MaxHealth = 15; // TODO: Move "magic number" to configs
        private const float AttackDelay = 0.75f; // TODO: Move "magic number" to configs

        private void Start()
        {
            _attackUnit.Init(_unitFactoryService, _gameUnitData.ProjectilesData[Const.Projectile.SimpleProjectile]);
            _attackUnit.StartEnemyCheck(AttackRadius, AttackDelay);

            _healthUnit.Init(MaxHealth);
            
            _signalBus.Subscribe<GameRestartSignal>(OnGameRestart);
        }

        private void OnGameRestart(GameRestartSignal _) => 
            _healthUnit.Init(MaxHealth);

        public void TakeDamage(int damage)
        {
            if (_healthUnit.TryReduceHealth(damage))
                _signalBus.TryFire<GameLoseSignal>();
        }

        private void OnDrawGizmosSelected() =>
            Gizmos.DrawWireSphere(transform.position, AttackRadius);
    }
}