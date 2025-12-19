using Scripts.Services.Bank;
using UnityEngine.UI;
using Zenject;

namespace Scripts.View.UI.Widgets
{
    public class TurretWidgetUI
    {
        private readonly Button _buildTurretSimple;
        private readonly Button _buildTurretSlowDown;
        private readonly SignalBus _signalBus;
        private readonly IBankService _bankService;

        public TurretWidgetUI(Button buildTurretSimple, Button buildTurretSlowDown, SignalBus signalBus, IBankService bankService)
        {
            _buildTurretSimple = buildTurretSimple;
            _buildTurretSlowDown = buildTurretSlowDown;
            _signalBus = signalBus;
            _bankService = bankService;
        }

        public void Start()
        {
            _buildTurretSimple.onClick.AddListener(BuildSimpleTurret);
            _buildTurretSlowDown.onClick.AddListener(BuildSlowDownTurret);
        }

        private void BuildSlowDownTurret()
        {
            
        }

        private void BuildSimpleTurret()
        {
            
        }

        public void OnDestroy()
        {
            _buildTurretSimple.onClick.RemoveListener(BuildSimpleTurret);
            _buildTurretSlowDown.onClick.RemoveListener(BuildSlowDownTurret);
        }
    }
}