using System;
using Scripts.Data.Units.Interfaces;
using Scripts.Services.UnitFactory;
using Scripts.Utils;
using Scripts.View.Ability;
using Scripts.View.GamePlay.Creep;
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

        private Vector3 _previousPosition;
        private string _projectileType;
        private bool _releaseRequested;

        void OnEnable() =>
            _releaseRequested = false;

        public void Init(IUnitFactoryService unitFactoryService, IProjectileData projectileData,
            Vector3 startPos, Transform destination, string projectileType)
        {
            _cachedTransform = transform;
            _projectileType = projectileType;

            _unitFactoryService = unitFactoryService;
            _projectileData = projectileData;
            _destination = destination;
            _cachedTransform.position = startPos;
        }

        private void Update()
        {
            if (_destination == null)
                return;

            if (_destination.gameObject.activeInHierarchy == false)
            {
                TryReleaseProjectile();
                return;
            }

            Vector3 direction = _destination.position - _cachedTransform.position;
            if (Physics.Raycast(_cachedTransform.position, direction, out RaycastHit hit, 0.5f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider != null && MonoUtil.TryGetComponentInParent(hit.collider.gameObject, out CreepMono creedMono))
                {
                    if (_projectileType == nameof(Const.Projectile.SlowDownProjectile))
                        creedMono.SlowDownEffect(new SlowDownAbility());

                    creedMono.TakeDamage(_projectileData.DamagePower);
                    TryReleaseProjectile();
                }
            }
            else
            {
                _cachedTransform.position += direction * (Time.deltaTime * _projectileData.Speed);
                _cachedTransform.rotation = Quaternion.LookRotation(direction, _cachedTransform.up);
            }
        }

        private void TryReleaseProjectile()
        {
            if (_releaseRequested)
                return;

            _releaseRequested = true;
            _unitFactoryService?.TryRelease(_projectileType, gameObject);
        }

        private void OnDisable() =>
            TryReleaseProjectile();
    }
}