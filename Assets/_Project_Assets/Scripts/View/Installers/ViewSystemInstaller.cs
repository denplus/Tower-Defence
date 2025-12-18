using UnityEngine;
using Zenject;

namespace Scripts.View.Installers
{
    [CreateAssetMenu(fileName = "AllViews", menuName = "Installers/ViewSystem")]
    public class ViewSystemInstaller : ScriptableObjectInstaller<ViewSystemInstaller>
    {
        [SerializeField] private ViewsPrefabMap _viewsPrefabMap = null;

        public override void InstallBindings()
        {
            Container.Bind<View.Installers.ViewSystem>().ToSelf().AsSingle().WithArguments(_viewsPrefabMap);
        }
    }
}