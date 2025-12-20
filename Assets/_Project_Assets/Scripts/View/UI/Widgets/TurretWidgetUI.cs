using Scripts._DI_Installers.Signals.Signals;
using Scripts.Services.Bank;
using Scripts.Utils;
using UnityEngine.UI;
using Zenject;

namespace Scripts.View.UI.Widgets
{
    public class TurretWidgetUI
    {
        private readonly Button _buildTurretSimple;
        private readonly Button _buildTurretSlowDown;
        private readonly SignalBus _signalBus;

        public TurretWidgetUI(Button buildTurretSimple, Button buildTurretSlowDown, SignalBus signalBus)
        {
            _buildTurretSimple = buildTurretSimple;
            _buildTurretSlowDown = buildTurretSlowDown;
            _signalBus = signalBus;
        }

        public void Start()
        {
            _buildTurretSimple.onClick.AddListener(BuildSimpleTurret);
            _buildTurretSlowDown.onClick.AddListener(BuildSlowDownTurret);
        }

        private void BuildSimpleTurret() => 
            _signalBus.TryFire(new BuildTurretSignal(Const.Turret.SimpleTurret));
        
        private void BuildSlowDownTurret() => 
            _signalBus.TryFire(new BuildTurretSignal(Const.Turret.SlowDownTurret));

        public void OnDestroy()
        {
            _buildTurretSimple.onClick.RemoveListener(BuildSimpleTurret);
            _buildTurretSlowDown.onClick.RemoveListener(BuildSlowDownTurret);
        }
    }
}