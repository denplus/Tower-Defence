using UnityEngine;
using Zenject;

namespace Scripts.Data.DI_Data
{
    [CreateAssetMenu(menuName = "Installers/ProjectDataInstaller")]
    public class ProjectDataInstaller : ScriptableObjectInstaller<ProjectDataInstaller>
    {
        [SerializeField] private PlayerControlData playerControlData;
        [SerializeField] private PlayerLiveData playerLiveData;
        
        public override void InstallBindings()
        {
            Container.Bind<IPlayerControlData>().FromInstance(playerControlData);
            Container.Bind<IPlayerLivesData>().FromInstance(playerLiveData);
        }
    }
}