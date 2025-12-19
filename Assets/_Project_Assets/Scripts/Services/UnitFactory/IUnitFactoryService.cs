using System;
using UnityEngine;

namespace Scripts.View.GamePlay.UnitFactory
{
    public interface IUnitFactoryService
    {
        bool TrySpawnUnit<T>(string type, out T comp) where T : MonoBehaviour;
        void Release(string type, GameObject obj);
    }
}