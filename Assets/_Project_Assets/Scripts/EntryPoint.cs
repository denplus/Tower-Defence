using System;
using Cysharp.Threading.Tasks;
using Scripts._DI_Installers.Signals;
using Scripts.Services.Analytics;
using Scripts.Services.Bank;
using Scripts.Services.Persistence;
using Scripts.Services.SceneManagement;
using Scripts.Utils;
using Scripts.View.GamePlay.UnitFactory;
using Zenject;

namespace Scripts
{
    public class EntryPoint : MonoInstaller
    {
        private ISceneService _sceneService;
        private IPersistentService _persistentService;

        public override async void InstallBindings()
        {
            try
            {
                await TryGetConfigs();
            }
            catch (Exception exception)
            {
                // log exception
            }
            finally
            {
                InitServices();
                await _sceneService.LoadSceneWithUnity(Const.Scenes.MainScene);
            }
        }

        private void InitServices()
        {
            DiContainer projContainer = ProjectContext.Instance.Container;
            SignalBusInstall _ = new SignalBusInstall(projContainer);

            projContainer.Bind<IPersistentService>().To<PersistentService>().AsSingle();
            projContainer.Bind<IUnitFactoryService>().To<UnitFactoryService>().AsSingle();
            projContainer.Bind<IBankService>().To<BankService>().AsSingle();

            SetupAnalyticsProvider(projContainer);

            _sceneService = new SceneService();
            projContainer.Bind<ISceneService>().FromInstance(_sceneService).AsSingle();
        }
        
        private async UniTask TryGetConfigs()
        {
            await UniTask.DelayFrame(1); // Here you can get some data from backend or set default one if no connection to server
        }

        private void SetupAnalyticsProvider(DiContainer projContainer)
        {
            IAnalyticsService analyticsService =
#if FIREBASE_ANALYTICS
                new FirebaseAnalyticsService();
#else
                new LocalAnalyticsService();
#endif
            projContainer.Bind<IAnalyticsService>().FromInstance(analyticsService).AsSingle();
        }
    }
}