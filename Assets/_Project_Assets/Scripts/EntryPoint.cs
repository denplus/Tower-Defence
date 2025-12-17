using Scripts.Services.Analytics;
using Scripts.Services.Persistence;
using Scripts.Services.SceneManagement;
using Scripts.Utils;
using Scripts.View._DI.Signals_DI;
using Zenject;

namespace Scripts
{
    public class EntryPoint : MonoInstaller
    {
        public override void InstallBindings()
        {
            DiContainer projContainer = ProjectContext.Instance.Container;
            SignalBusInstall _ = new SignalBusInstall(projContainer);
            SignalBus signalBus = projContainer.Resolve<SignalBus>();

            IPersistentService persistentService = new PersistentService();
            projContainer.Bind<IPersistentService>().FromInstance(persistentService).AsSingle();

            IAnalyticsService analyticsService =
#if FIREBASE_ANALYTICS
                new FirebaseAnalyticsService();
#else
                new LocalAnalyticsService(persistentService);
#endif
            projContainer.Bind<IAnalyticsService>().FromInstance(analyticsService).AsSingle();

            ISceneService sceneService = new SceneService();
            projContainer.Bind<ISceneService>().FromInstance(sceneService).AsSingle();

            sceneService.LoadSceneWithUnity(Const.SceneNames.Scenes.MainScene);
        }
    }
}