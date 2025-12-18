using System;
using Scripts._DI_Installers.Signals.Signals;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Scripts.View.UI
{
    public class ManagerUI : MonoBehaviour
    {
        [SerializeField] private Button _restartBtn;
        [SerializeField] private TMP_Text _balanceText;
        
        private SignalBus _signalBus;

        [Inject]
        private void Init(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        private void Start()
        {
            _restartBtn.onClick.AddListener(RestartGamePlay);
        }

        private void RestartGamePlay()
        {
            _signalBus.TryFire(new GameRestartSignal());
        }

        private void OnDestroy()
        {
            _restartBtn.onClick.RemoveListener(RestartGamePlay);
        }
    }
}