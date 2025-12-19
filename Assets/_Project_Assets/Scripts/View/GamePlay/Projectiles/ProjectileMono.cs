using Scripts.Data.Units.Interfaces;
using Scripts.Utils;
using Scripts.View.GamePlay.Creep;
using Scripts.View.GamePlay.UnitFactory;
using UnityEngine;

namespace Scripts.View.GamePlay.Projectiles
{
    public class ProjectileMono : MonoBehaviour
    {
        private Coroutine _coroutine;
        private IUnitFactoryService _unitFactoryService;
        private IProjectileData _projectileData;
        private Transform _destination;
        private Transform _cachedTransform;

        public void Init(IUnitFactoryService unitFactoryService, IProjectileData projectileData, Vector3 startPos, Transform destination)
        {
            _cachedTransform = transform;

            _unitFactoryService = unitFactoryService;
            _projectileData = projectileData;
            _destination = destination;
            _cachedTransform.position = startPos;
        }

        private void Update()
        {
            if (_destination == null)
                return;

            Vector3 direction = _destination.position - _cachedTransform.position;
            if (Physics.Raycast(_cachedTransform.position, direction, out RaycastHit hit, 0.5f))
            {
                if (hit.collider != null && MonoUtil.TryGetComponentInParent(hit.collider.gameObject, out CreepMono creedMono))
                {
                    creedMono.TakeDamage(_projectileData.DamagePower);
                    _unitFactoryService.TryRelease(nameof(Const.Projectile.SimpleProjectile), gameObject);
                }
            }
            else
            {
                _cachedTransform.position += direction * (Time.deltaTime * _projectileData.Speed);
                _cachedTransform.rotation = Quaternion.LookRotation(direction, _cachedTransform.up);
            }
        }
    }
}