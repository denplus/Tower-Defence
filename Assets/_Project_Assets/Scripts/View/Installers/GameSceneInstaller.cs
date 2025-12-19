using Scripts.View.GamePlay;
using Scripts.View.GamePlay.Controllers;
using Scripts.View.GamePlay.Input;
using Scripts.View.UI;
using Zenject;

namespace Scripts.View.Installers
{
    public class GameSceneInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<SpawnPointsMono>().FromComponentInHierarchy().AsSingle();
            Container.Bind<PlayerCampMono>().FromComponentInHierarchy().AsSingle();
            
            Container.BindInterfacesAndSelfTo<SpawnController>().AsSingle();
            
            Container.Bind<EnemySpawnerMono>().FromComponentInHierarchy().AsSingle();
            Container.Bind<InputProvider>().FromComponentInHierarchy().AsSingle();
            Container.Bind<ManagerUI>().FromComponentInHierarchy().AsSingle();
        }
    }
}