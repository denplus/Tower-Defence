using Scripts.Data.UnitsSpawning;
using UnityEngine;
using Zenject;

namespace Scripts.Services.UnitFactory
{
    public class UnitFactoryService : IUnitFactoryService
    {
        [Inject] private DiContainer _container;
        [Inject] private EnemySpawningData _enemySpawningData;

        public T TryGetUnit<T>() where T : Object
        {
            
            return null;
        }
    }
}