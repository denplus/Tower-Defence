using System.Globalization;
using Scripts.Data;
using Scripts.Signals_DI.Signals;
using Scripts.View.ViewSystem_DI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Scripts.View.View
{
    public class GameHUDView : MonoBehaviour
    {
        [SerializeField] private Button settingsBtn;

        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text distanceText;
        [SerializeField] private TMP_Text diamondsText;

        private int _currentDiamonds;
        private int _currentDistance;

        private SignalBus _signalBus;
        private IPlayerLivesData _playerLivesData;
        private ViewSystem _viewSystem;

        [Inject]
        private void Init(SignalBus signalBus, IPlayerLivesData playerLivesData, ViewSystem viewSystem)
        {
            _signalBus = signalBus;
            _playerLivesData = playerLivesData;
            _viewSystem = viewSystem;

            _signalBus.Subscribe<PlayerDiamondsCollectSignal>(OnPlayerDiamondsCollectSignal);
            _signalBus.Subscribe<PlayerHealthChangeSignal>(OnPlayerHealthChangeSignal);
            _signalBus.Subscribe<PlayerDistanceChangeSignal>(OnPlayerDistanceChangeSignal);

            settingsBtn.onClick.AddListener(OpenSettings);
        }
        
        private void Start()
        {
            healthText.text = _playerLivesData.MaxLives.ToString();
            diamondsText.text = "0";
            distanceText.text = "0";
        }

        private async void OpenSettings()
        {
            await _viewSystem.Show<GameSettingsPopup>();
        }

        private void OnPlayerDistanceChangeSignal(PlayerDistanceChangeSignal signal)
        {
            distanceText.text = signal.Distance.ToString(CultureInfo.InvariantCulture);
        }
      
        private async void OnPlayerDiamondsCollectSignal()
        {
            _currentDiamonds++;
            diamondsText.text = _currentDiamonds.ToString();

            // TODO: move to settings collected diamonds amount to show popup
            if (_currentDiamonds % 10 == 0)
                await _viewSystem.Show<GameCongratulationsPopup>();
        }

        private void OnPlayerHealthChangeSignal(PlayerHealthChangeSignal signal)
        {
            healthText.text = signal.Health.ToString();
        }

        private void OnDestroy()
        {
            settingsBtn.onClick.RemoveListener(OpenSettings);
            _signalBus.TryUnsubscribe<PlayerDiamondsCollectSignal>(OnPlayerDiamondsCollectSignal);
        }
    }
}