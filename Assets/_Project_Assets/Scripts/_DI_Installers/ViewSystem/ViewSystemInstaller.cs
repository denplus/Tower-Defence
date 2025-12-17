using UnityEngine;
using Zenject;

namespace Scripts._DI_Installers.ViewSystem
{
    [CreateAssetMenu(fileName = "AllViews", menuName = "Installers/ViewSystem")]
    public class ViewSystemInstaller : ScriptableObjectInstaller<ViewSystemInstaller>
    {
        [SerializeField] private ViewsPrefabMap _viewsPrefabMap = null;

        public override void InstallBindings()
        {
            Container.Bind<ViewSystem>().ToSelf().AsSingle().WithArguments(_viewsPrefabMap);
        }
    }
}