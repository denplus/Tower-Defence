using System;
using Scripts.Data.Units;
using Scripts.Data.Units.Interfaces;
using Scripts.Services.Bank;
using Scripts.Utils;
using Scripts.View.GamePlay.Turret;
using Scripts.View.GamePlay.UnitFactory;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Scripts.View.GamePlay.Controllers
{
    public class TurretBuildController : IDisposable
    {
        private readonly Camera _camera;
        private readonly GameObject _dummy;

        private readonly IUnitFactoryService _unitFactoryService;
        private readonly IBankService _bankService;
        private readonly ITurretData _turretData;

        private readonly RaycastHit[] _raycast = new RaycastHit[8];
        private readonly Const.Turret _turretType;

        private bool _mouseClicked;

        public TurretBuildController(Camera camera, IUnitFactoryService unitFactoryService, IBankService bankService,
            Const.Turret turretType, TurretData turretData)
        {
            _camera = camera;
            _unitFactoryService = unitFactoryService;
            _bankService = bankService;
            _turretType = turretType;
            _turretData = turretData;

            _dummy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            if (_dummy.TryGetComponent(out Renderer renderer))
                renderer.material.color = turretType == Const.Turret.SimpleTurret ? Color.red : Color.blue;
        }

        public bool CanTick(float _)
        {
            _mouseClicked = Input.GetMouseButton(0);
            
            Array.Clear(_raycast, 0, _raycast.Length);
            
            // Check for non-walkable zones to not place turret
            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
            if (Physics.RaycastNonAlloc(ray, _raycast, 1000f, ~0, QueryTriggerInteraction.Collide) > 0)
            {
                int notNullCount = 0;
                for (int i = 0; i < _raycast.Length; i++)
                {
                    if (_raycast[i].collider != null)
                        notNullCount++;
                }

                if (notNullCount == 1) // only hit terrain, so can place turret
                {
                    foreach (var raycast in _raycast)
                    {
                        if (raycast.collider == null)
                            continue;

                        _dummy.transform.position = raycast.point;
                        
                        if (InputUtil.IsOverUI(Input.mousePosition) == false && _mouseClicked)
                        {
                            if (_bankService.TryBuy(_turretData.BuildCost) && _unitFactoryService.TrySpawnUnit(GetTurretType(), out TurretMono turretMono))
                                turretMono.transform.position = raycast.point;

                            Object.Destroy(_dummy);

                            return false;
                        }
                    }
                }
            }

            return true;
        }

        private string GetTurretType() => _turretType switch
        {
            Const.Turret.SlowDownTurret => nameof(Const.Turret.SlowDownTurret),
            _ => nameof(Const.Turret.SimpleTurret)
        };

        public void Dispose()
        {
            Object.Destroy(_dummy);
        }
    }
}