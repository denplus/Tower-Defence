using System;
using UnityEngine;

namespace Scripts.View.GamePlay.UnitFactory
{
    public interface IUnitFactoryService
    {
        bool TrySpawnUnit<T>(Type type, out T comp) where T : MonoBehaviour;
        void Release(Type type, GameObject obj);
    }
}