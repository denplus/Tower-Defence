using Scripts.Data.Saves;
using Scripts.Services.Interfaces;
using Scripts.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Scripts.View.View
{
    public class LobbySceneView : MonoBehaviour
    {
        [SerializeField] private Button newGameBtn;
        [SerializeField] private Button exitBtn;

        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text distanceText;
        [SerializeField] private TMP_Text diamondsText;

        private ISceneService _sceneService;
        private IPersistentService _persistentService;

        [Inject]
        private void Init(ISceneService sceneService, IPersistentService persistentService)
        {
            _sceneService = sceneService;
            _persistentService = persistentService;
        }

        private void Start()
        {
            newGameBtn.onClick.AddListener(StartNewGame);
            exitBtn.onClick.AddListener(ExitGame);

            SavePlayerStatsData playerStatsData = _persistentService.Load<SavePlayerStatsData>();
            healthText.text = playerStatsData?.Lives.ToString() ?? "0";
            distanceText.text = playerStatsData?.Distance.ToString() ?? "0";
            diamondsText.text = playerStatsData?.Diamonds.ToString() ?? "0";
        }

        private void StartNewGame() =>
            _sceneService.LoadSceneWithUnity(Const.SceneNames.Scenes.Game);

        private void ExitGame() =>
            Application.Quit();

        private void OnDestroy()
        {
            newGameBtn.onClick.RemoveListener(StartNewGame);
            exitBtn.onClick.RemoveListener(ExitGame);
        }
    }
}