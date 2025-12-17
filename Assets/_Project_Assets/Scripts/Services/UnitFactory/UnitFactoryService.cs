using Scripts.Data.Units;
using UnityEngine;
using Zenject;

namespace Scripts.Services.UnitFactory
{
    public class UnitFactoryService : IUnitFactoryService
    {
        [Inject] private DiContainer _container;
        [Inject] private EnemyUnitData _enemyUnitData;

        public T TryGetUnit<T>() where T : Object
        {
            _enemyUnitData.value = 10;
            
            return null;
        }
    }
}