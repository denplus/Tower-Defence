using System.Collections;
using Scripts._DI_Installers.Signals.Signals;
using Scripts.Data.Units;
using Scripts.Utils;
using Scripts.View.GamePlay.Creep;
using Scripts.View.GamePlay.Health;
using Scripts.View.GamePlay.Projectiles;
using Scripts.View.GamePlay.UnitFactory;
using UnityEngine;
using Zenject;

namespace Scripts.View.GamePlay
{
    [RequireComponent(typeof(HealthUnitMono))]
    public class PlayerCampMono : MonoBehaviour, IDamageable
    {
        [SerializeField] private HealthUnitMono _healthUnit;

        [Inject] private GameUnitData _gameUnitData;
        [Inject] private IUnitFactoryService _unitFactoryService;
        [Inject] private SignalBus _signalBus;

        private const int AttackRadius = 15; // TODO: Move "magic number" to configs
        private const int MaxHealth = 15; // TODO: Move "magic number" to configs
        private const float AttackDelay = 0.5f; // TODO: Move "magic number" to configs
        private readonly Collider[] _colliders = new Collider[64];

        private WaitForSeconds _wait;
        private int _enemyMask;
        private Coroutine _checkEnemiesAround;

        private void Start()
        {
            _enemyMask = LayerMask.GetMask("Enemy");
            _wait = new WaitForSeconds(AttackDelay); 

            _healthUnit.Init(MaxHealth);

            if (_checkEnemiesAround != null)
                StopCoroutine(_checkEnemiesAround);
            _checkEnemiesAround = StartCoroutine(CheckEnemiesAround());
        }

        private IEnumerator CheckEnemiesAround()
        {
            while (gameObject.activeInHierarchy)
            {
                yield return _wait;

                if (Physics.OverlapSphereNonAlloc(transform.position, AttackRadius, _colliders, _enemyMask, QueryTriggerInteraction.Ignore) > 0)
                {
                    // TODO: implement sort by distance
                    
                    foreach (var enemyCollider in _colliders)
                    {
                        if (enemyCollider != null && MonoUtil.TryGetComponentInParent(enemyCollider.gameObject, out CreepMono creepMono))
                        {
                            FireProjectile(creepMono);
                            break;
                        }
                    }
                }
            }
        }

        private void FireProjectile(CreepMono creepMono)
        {
            if (_unitFactoryService.TrySpawnUnit(nameof(Const.Projectile.SimpleProjectile), out ProjectileMono projectile))
                projectile.Init(_unitFactoryService, _gameUnitData.ProjectilesData[Const.Projectile.SimpleProjectile], transform.position, creepMono.transform);
        }

        public void TakeDamage(int damage)
        {
            if (_healthUnit.TryReduceHealth(damage))
                _signalBus.TryFire<GameLoseSignal>();
        }

        private void OnDrawGizmosSelected() =>
            Gizmos.DrawWireSphere(transform.position, AttackRadius);
    }
}