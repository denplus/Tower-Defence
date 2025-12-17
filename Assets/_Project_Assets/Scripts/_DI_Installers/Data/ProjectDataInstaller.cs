using Scripts.Data.Units;
using Scripts.Data.UnitsSpawning;
using UnityEngine;
using Zenject;

namespace Scripts._DI_Installers.Data
{
    [CreateAssetMenu(menuName = "Installers/ProjectDataInstaller")]
    public class ProjectDataInstaller : ScriptableObjectInstaller<ProjectDataInstaller>
    {
       [SerializeField] private EnemySpawningData _enemySpawningData; 
       [SerializeField] private GameUnitData _gameUnitData; 
        
        public override void InstallBindings()
        {
            Container.BindInstance(_enemySpawningData);
            Container.BindInstance(_gameUnitData);
        }
    }
}