using Cysharp.Threading.Tasks;
using Scripts._DI_Installers.Signals.Signals;
using Scripts.Services.Bank;
using Scripts.View.Installers;
using Scripts.View.UI.Popups;
using Scripts.View.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Scripts.View.UI
{
    public class ManagerUI : MonoBehaviour
    {
        [Header("Texts"), SerializeField] private TMP_Text _balanceText;
        [SerializeField] private TMP_Text _waveText;
        [Header("Buttons"), SerializeField] private Button _restartBtn;
        [SerializeField] private Button _buildTurretSimple;
        [SerializeField] private Button _buildTurretSlowDown;

        private SignalBus _signalBus;
        private ViewSystem _viewSystem;
        private IBankService _bankService;

        private TurretWidgetUI _turretWidgetUI;
        private TextInfoWidgetUI _textInfoWidgetUI;

        [Inject]
        private void Init(SignalBus signalBus, ViewSystem viewSystem, IBankService bankService)
        {
            _signalBus = signalBus;
            _viewSystem = viewSystem;
            _bankService = bankService;
        }

        private void Start()
        {
            _turretWidgetUI = new TurretWidgetUI(_buildTurretSimple, _buildTurretSlowDown, _signalBus);
            _turretWidgetUI.Start();

            _textInfoWidgetUI = new TextInfoWidgetUI(_balanceText, _waveText, _signalBus, _bankService);
            _textInfoWidgetUI.Start();

            _restartBtn.onClick.AddListener(RestartGamePlay);

            _signalBus.Subscribe<GameLoseSignal>(OnGameLose);
            _signalBus.Subscribe<GameWinSignal>(OnGameWin);
            _signalBus.Subscribe<GameRestartSignal>(OnGameRestart);
        }

        private void OnGameLose(GameLoseSignal signal) =>
            _viewSystem.Show<LosePopupUI>().Forget();

        private void OnGameWin(GameWinSignal signal) =>
            _viewSystem.Show<WinPopupUI>().Forget();

        private void RestartGamePlay() =>
            _signalBus.TryFire(new GameRestartSignal());

        private void OnGameRestart() =>
            _textInfoWidgetUI.Reset();

        private void OnDestroy()
        {
            _turretWidgetUI.OnDestroy();
            _textInfoWidgetUI.OnDestroy();

            _restartBtn.onClick.RemoveListener(RestartGamePlay);

            _signalBus.TryUnsubscribe<GameLoseSignal>(OnGameLose);
            _signalBus.TryUnsubscribe<GameWinSignal>(OnGameWin);
            _signalBus.TryUnsubscribe<GameRestartSignal>(OnGameRestart);
        }
    }
}