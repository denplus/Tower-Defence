using UnityEngine;
using Zenject;

namespace Scripts.Data.DI_Data
{
    [CreateAssetMenu(menuName = "Installers/ProjectDataInstaller")]
    public class ProjectDataInstaller : ScriptableObjectInstaller<ProjectDataInstaller>
    {
        public override void InstallBindings()
        {
        }
    }
}