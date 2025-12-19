using System.Collections;
using Scripts.Data.Units;
using Scripts.Services.GameUnitsTypes;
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
    public class PlayerCampMono : MonoBehaviour
    {
        [Inject] private GameUnitData _gameUnitData;
        [Inject] private IUnitFactoryService _unitFactoryService;

        private const int AttackRadius = 15; // TODO: Move "magic number" to configs
        private readonly Collider[] _colliders = new Collider[64];

        private HealthUnitMono _healthUnit;
        private WaitForSeconds _wait;
        private int _enemyMask;
        private Coroutine _checkEnemiesAround;

        private void Start()
        {
            _healthUnit = GetComponent<HealthUnitMono>();
            _enemyMask = LayerMask.GetMask("Enemy");
            _wait = new WaitForSeconds(0.5f); // TODO: Move "magic number" to configs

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
                    foreach (var enemyCollider in _colliders)
                    {
                        if (enemyCollider != null && MonoUtil.TryGetComponentInParent(enemyCollider.gameObject, out CreepMono creepMono))
                        {
                            if (_unitFactoryService.TrySpawnUnit(typeof(SimpleProjectile), out ProjectileMono projectile))
                                projectile.Init(_unitFactoryService, _gameUnitData.ProjectilesData[Const.ProjectileTypes.Simple], transform.position, creepMono.transform);

                            break;
                        }
                    }
                }
            }
        }

        void OnDrawGizmosSelected() =>
            Gizmos.DrawWireSphere(transform.position, AttackRadius);
    }
}