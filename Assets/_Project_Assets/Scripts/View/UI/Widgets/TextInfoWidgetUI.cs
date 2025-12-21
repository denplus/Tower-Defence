using Scripts._DI_Installers.Signals.Signals;
using Scripts.Services.Bank;
using TMPro;
using Zenject;

namespace Scripts.View.UI.Widgets
{
    public class TextInfoWidgetUI
    {
        private readonly TMP_Text _balanceText;
        private readonly TMP_Text _waveText;
        private readonly SignalBus _signalBus;
        private readonly IBankService _bankService;

        public TextInfoWidgetUI(TMP_Text balanceText, TMP_Text waveText, SignalBus signalBus, IBankService bankService)
        {
            _balanceText = balanceText;
            _waveText = waveText;
            _signalBus = signalBus;
            _bankService = bankService;
        }

        public void Start()
        {
            _signalBus.Subscribe<BalanceChangedSignal>(OnBalanceChange);
            _signalBus.Subscribe<EnemyWaveСompleteSignal>(OnEnemyWaveСompleteSignal);

            Reset();
        }
        
        public void Reset()
        {
            _balanceText.text = $"Balance: {_bankService.CoinsBalance}";
            _waveText.text = $"Wave: 1";
        }

        private void OnEnemyWaveСompleteSignal(EnemyWaveСompleteSignal signal) => 
            _waveText.text = $"Wave: {signal.WaveNumber + 1}";

        private void OnBalanceChange(BalanceChangedSignal signal) =>
            _balanceText.text = $"Balance: {signal.Coins}";

        public void OnDestroy()
        {
            _signalBus.TryUnsubscribe<BalanceChangedSignal>(OnBalanceChange);
            _signalBus.TryUnsubscribe<EnemyWaveСompleteSignal>(OnEnemyWaveСompleteSignal);
        }
    }
}