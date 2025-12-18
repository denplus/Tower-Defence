using Scripts.Data.Units;
using Scripts.Data.UnitsSpawning;
using Scripts.Data.UnitsSpawning.Interfaces;
using UnityEngine;
using Zenject;

namespace Scripts._DI_Installers.Data
{
    [CreateAssetMenu(menuName = "Installers/ProjectDataInstaller")]
    public class ProjectDataInstaller : ScriptableObjectInstaller<ProjectDataInstaller>
    {
       [SerializeField] private EnemyWavesData _enemyWavesData; 
       [SerializeField] private GameUnitData _gameUnitData; 
        
        public override void InstallBindings()
        {
            Container.Bind<IEnemyWavesData>().FromInstance(_enemyWavesData);
            Container.BindInstance(_gameUnitData);
        }
    }
}