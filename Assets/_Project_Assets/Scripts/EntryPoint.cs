using Scripts.Data.Saves;
using Scripts.Services;
using Scripts.Services.Analytics;
using Scripts.Services.Interfaces;
using Scripts.Signals_DI;
using Scripts.Utils;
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

            ISettingsProvider settingsProvider = new SettingsProvider();
            projContainer.Bind<ISettingsProvider>().FromInstance(settingsProvider).AsSingle();

            IAnalyticsService analyticsService = new LocalAnalyticsService(persistentService);
            projContainer.Bind<IAnalyticsService>().FromInstance(analyticsService).AsSingle();
            // projContainer.BindInterfacesAndSelfTo<FirebaseAnalyticsService>().AsSingle(); // TODO: uncomment when Firebase solution will be ready

            ISceneService sceneService = new SceneService();
            projContainer.Bind<ISceneService>().FromInstance(sceneService).AsSingle();

            SetSaveDefaultValue(persistentService, settingsProvider);
            
            sceneService.LoadSceneWithUnity(Const.SceneNames.Scenes.MainScene);
        }

        private void SetSaveDefaultValue(IPersistentService persistentService, ISettingsProvider settingsProvider)
        {
            var eventsData = persistentService.Load<SaveLocalAnalyticsEventsData>();
            if (eventsData == null)
            {
                persistentService.Save(new SaveLocalAnalyticsEventsData());
            }
        }
    }
}