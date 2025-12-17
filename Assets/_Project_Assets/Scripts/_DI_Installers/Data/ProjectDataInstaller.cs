using Scripts.Data.Units;
using UnityEngine;
using Zenject;

namespace Scripts._DI_Installers.Data
{
    [CreateAssetMenu(menuName = "Installers/ProjectDataInstaller")]
    public class ProjectDataInstaller : ScriptableObjectInstaller<ProjectDataInstaller>
    {
       [SerializeField] private EnemyUnitData _enemyUnitData; 
        
        public override void InstallBindings()
        {
            Container.BindInstance(_enemyUnitData);
        }
    }
}