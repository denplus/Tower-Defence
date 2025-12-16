using UnityEngine;
using Zenject;

namespace Scripts.View.ViewSystem_DI
{
    [CreateAssetMenu(fileName = "AllViews", menuName = "Installers/ProjectData/ViewSystem")]
    public class ViewSystemInstaller : ScriptableObjectInstaller<ViewSystemInstaller>
    {
        [SerializeField] private ViewsPrefabMap viewsPrefabMap = null;

        public override void InstallBindings()
        {
            Container.Bind<ViewSystem>().ToSelf().AsSingle().WithArguments(viewsPrefabMap);
        }
    }
}