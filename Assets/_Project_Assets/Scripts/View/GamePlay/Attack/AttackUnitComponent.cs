using System.Collections;
using Scripts.Data.Units.Interfaces;
using Scripts.Utils;
using Scripts.View.GamePlay.Creep;
using Scripts.View.GamePlay.Projectiles;
using Scripts.View.GamePlay.UnitFactory;
using UnityEngine;

namespace Scripts.View.GamePlay.Attack
{
    public class AttackUnitComponent : MonoBehaviour
    {
        private readonly Collider[] _colliders = new Collider[32];

        private IUnitFactoryService _unitFactoryService;
        private WaitForSeconds _wait;
        private int _enemyMask;
        private Coroutine _checkEnemiesAround;
        private int _attackRadius;
        private IProjectileData _projectileData;
        private string _projectileType;

        public void Init(IUnitFactoryService unitFactoryService, IProjectileData projectileData,
            string projectileType = nameof(Const.Projectile.SimpleProjectile))
        {
            _unitFactoryService = unitFactoryService;
            _projectileData = projectileData;
            _projectileType = projectileType;
        }

        public void StartEnemyCheck(int attackRadius, float attackDelay)
        {
            _attackRadius = attackRadius;
            _wait = new WaitForSeconds(attackDelay);
            _enemyMask = LayerMask.GetMask("Enemy");

            if (_checkEnemiesAround != null)
                StopCoroutine(_checkEnemiesAround);
            _checkEnemiesAround = StartCoroutine(CheckEnemiesAround());
        }

        private IEnumerator CheckEnemiesAround()
        {
            while (gameObject.activeInHierarchy)
            {
                yield return _wait;

                if (Physics.OverlapSphereNonAlloc(transform.position, _attackRadius, _colliders, _enemyMask, QueryTriggerInteraction.Ignore) > 0)
                {
                    // TODO: implement sort by distance

                    foreach (var enemyCollider in _colliders)
                    {
                        if (enemyCollider != null && MonoUtil.TryGetComponentInParent(enemyCollider.gameObject, out CreepMono creepMono))
                        {
                            FireProjectile(creepMono.transform);
                            break;
                        }
                    }
                }
            }
        }

        private void FireProjectile(Transform target)
        {
            if (_unitFactoryService.TrySpawnUnit(_projectileType, out ProjectileMono projectile))
                projectile.Init(_unitFactoryService, _projectileData, transform.position, target, _projectileType);
        }
    }
}