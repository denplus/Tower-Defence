using System;
using System.Collections.Generic;
using Scripts.Data.Units;
using Scripts.Services.GameUnitsTypes;
using Scripts.Utils;
using UnityEngine;
using UnityEngine.Pool;
using Zenject;

namespace Scripts.View.GamePlay.UnitFactory
{
    public class UnitFactoryService : IUnitFactoryService, IDisposable
    {
        [Inject] private DiContainer _container;

        private readonly IDictionary<Type, IObjectPool<GameObject>> _unitMap = new Dictionary<Type, IObjectPool<GameObject>>(32);

        public UnitFactoryService(GameUnitData gameUnitData)
        {
            _unitMap.TryAdd(typeof(SimpleCreep), AddPool(gameUnitData.EnemiesData[Const.EnemyTypes.SimpleCreep].Prefab, 64));
            _unitMap.TryAdd(typeof(HeavyCreep), AddPool(gameUnitData.EnemiesData[Const.EnemyTypes.HeavyCreep].Prefab, 64));
        }

        public T TryGetUnit<T>(Type type, Vector3 position, Quaternion rotation, Transform parent = null) where T : MonoBehaviour
        {
            var inst = _unitMap[type].Get();
            inst.transform.SetParent(parent, worldPositionStays: false);
            inst.transform.SetPositionAndRotation(position, rotation);
            return inst.TryGetComponent<T>(out var comp) ? comp : null;
        }

        public T TryGetUnit<T>(Type type) where T : MonoBehaviour
        {
            var inst = _unitMap[type].Get();
            return inst.TryGetComponent<T>(out var comp) ? comp : null;
        }

        public void Release(Type type, GameObject obj)
        {
            _unitMap[type].Release(obj);
        }

        private IObjectPool<GameObject> AddPool(GameObject prefab, int defaultCapacity = 32, int maxSize = 256, bool collectionCheck = true)
        {
            return new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    var inst = _container.InstantiatePrefab(prefab);
                    inst.gameObject.SetActive(false);
                    return inst;
                },
                actionOnGet: inst => inst.gameObject.SetActive(true),
                actionOnRelease: inst => inst.gameObject.SetActive(false),
                actionOnDestroy: inst =>
                {
                    if (inst) UnityEngine.Object.Destroy(inst.gameObject);
                },
                collectionCheck: collectionCheck,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize
            );
        }

        public void Dispose() =>
            _unitMap.Clear();
    }
}