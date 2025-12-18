using System;
using UnityEngine;

namespace Scripts.View.GamePlay.UnitFactory
{
    public interface IUnitFactoryService
    {
        T TryGetUnit<T>(Type type) where T : MonoBehaviour;
        T TryGetUnit<T>(Type type, Vector3 position, Quaternion rotation, Transform parent = null) where T : MonoBehaviour;
        void Release(Type type, GameObject obj);
    }
}