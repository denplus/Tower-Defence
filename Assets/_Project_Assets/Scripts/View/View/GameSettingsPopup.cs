using Scripts.Data.Saves;
using Scripts.Services.Interfaces;
using Scripts.Utils;
using Scripts.View.ViewSystem_DI;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Scripts.View.View
{
    public class GameSettingsPopup : BaseUI
    {
        [SerializeField] private Toggle musicToggle;
        [SerializeField] private Toggle soundToggle;
        [SerializeField] private Button backToLobbyBtn;

        private ISceneService _sceneService;
        private IPersistentService _persistentService;
        private ISettingsProvider _settingsProvider;
        private ViewSystem _viewSystem;

        [Inject]
        private void Init(ISceneService sceneService, IPersistentService persistentService, ISettingsProvider settingsProvider, ViewSystem viewSystem)
        {
            _sceneService = sceneService;
            _persistentService = persistentService;
            _settingsProvider = settingsProvider;
            _viewSystem = viewSystem;

            var settingsData = persistentService.Load<SaveSettingsData>();
            if (settingsData != null)
            {
                _settingsProvider.IsMusicOn = settingsData.MusicOn;
                _settingsProvider.IsSoundOn = settingsData.SoundOn;

                musicToggle.isOn = settingsData.MusicOn;
                soundToggle.isOn = settingsData.SoundOn;
            }
        }

        protected override void Start()
        {
            base.Start();

            musicToggle.onValueChanged.AddListener(MusicToggled);
            soundToggle.onValueChanged.AddListener(SoundToggled);
            backToLobbyBtn.onClick.AddListener(BackToLobby);
        }

        private void BackToLobby()
        {
            _viewSystem.HideAll();
            _sceneService.LoadSceneWithUnity(Const.SceneNames.Scenes.Lobby);
        }

        private void SoundToggled(bool isOn)
        {
            _settingsProvider.IsSoundOn = isOn;
            SaveData();
        }

        private void MusicToggled(bool isOn)
        {
            _settingsProvider.IsMusicOn = isOn;
            SaveData();
        }

        private void SaveData()
        {
            _persistentService.Save(new SaveSettingsData
            {
                MusicOn = _settingsProvider.IsMusicOn,
                SoundOn = _settingsProvider.IsSoundOn
            });
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            musicToggle.onValueChanged.RemoveListener(MusicToggled);
            soundToggle.onValueChanged.RemoveListener(SoundToggled);
            backToLobbyBtn.onClick.RemoveListener(BackToLobby);
        }
    }
}