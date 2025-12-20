using System;
using Scripts._DI_Installers.Signals.Signals;
using Scripts.Data.Units;
using Scripts.Services.Bank;
using Scripts.Utils;
using Scripts.View.GamePlay.Controllers;
using Scripts.View.GamePlay.UnitFactory;
using UnityEngine;
using Zenject;

namespace Scripts.View.GamePlay
{
    public class TurretBuilderMono : MonoBehaviour
    {
        [Inject] private SignalBus _signalBus;
        [Inject] private IUnitFactoryService _unitFactoryService;
        [Inject] private IBankService _bankService;
        [Inject] private GameUnitData _gameUnitData;

        private TurretBuildController _turretBuildController;

        private void Start()
        {
            _signalBus.Subscribe<BuildTurretSignal>(OnBuildTurretSignal);
        }

        private void OnBuildTurretSignal(BuildTurretSignal signal)
        {
            _turretBuildController?.Dispose();
            _turretBuildController = null;
            _turretBuildController = new TurretBuildController(Camera.main, _unitFactoryService, _bankService,
                signal.TurretType, _gameUnitData.TurretsData[signal.TurretType]);
        }

        private void Update()
        {
            if (_turretBuildController?.CanTick(Time.deltaTime) == false)
            {
                _turretBuildController?.Dispose();
                _turretBuildController = null;
            }
        }

        private void OnDestroy()
        {
            _turretBuildController?.Dispose();
            _turretBuildController = null;
            _signalBus.TryUnsubscribe<BuildTurretSignal>(OnBuildTurretSignal);
        }
    }
}