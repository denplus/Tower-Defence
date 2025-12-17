using UnityEngine;

namespace Scripts.Services.UnitFactory
{
    public interface IUnitFactoryService
    {
        T TryGetUnit<T>() where T : Object;
    }
}