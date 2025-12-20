using Scripts.Data.Units;
using Scripts.Data.Units.Interfaces;
using Scripts.Utils;
using Scripts.View.GamePlay.Attack;
using Scripts.View.GamePlay.UnitFactory;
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
    }
}