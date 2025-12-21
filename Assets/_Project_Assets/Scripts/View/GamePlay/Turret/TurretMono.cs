using System;
using Scripts.Data.Units;
using Scripts.Data.Units.Interfaces;
using Scripts.Services.UnitFactory;
using Scripts.Utils;
using Scripts.View.GamePlay.Attack;
using UnityEngine;
using Zenject;

namespace Scripts.View.GamePlay.Turret
{
    [RequireComponent(typeof(AttackUnitComponent))]
    public class TurretMono : MonoBehaviour
    {
        [SerializeField] private Const.Turret _turretType;
        [SerializeField] private AttackUnitComponent _attackUnit;

        [Inject] private GameUnitData _gameUnitData;
        [Inject] private IUnitFactoryService _unitFactoryService;

        private bool _releaseRequested;

        void OnEnable() =>
            _releaseRequested = false;

        private void Start()
        {
            ITurretData turretData = _gameUnitData.TurretsData[_turretType];

            _attackUnit.Init(_unitFactoryService, turretData.ProjectileData, GetProjectileType());
            _attackUnit.StartEnemyCheck(turretData.AttackRadius, turretData.AttackDelay);
        }

        private string GetProjectileType() => _turretType switch
        {
            Const.Turret.SlowDownTurret => nameof(Const.Projectile.SlowDownProjectile),
            _ => nameof(Const.Projectile.SimpleProjectile)
        };

        private string GetTurretType() => _turretType switch
        {
            Const.Turret.SlowDownTurret => nameof(Const.Turret.SlowDownTurret),
            _ => nameof(Const.Turret.SimpleTurret)
        };

        private void OnDisable()
        {
            if (_releaseRequested)
                return;

            _releaseRequested = true;
            _unitFactoryService?.TryRelease(GetTurretType(), gameObject);
        }
    }
}