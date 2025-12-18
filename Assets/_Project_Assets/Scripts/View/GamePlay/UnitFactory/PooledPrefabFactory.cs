using System;
using Scripts.Data.Units;
using Scripts.View.GamePlay;
using Scripts.View.GamePlay.Creep;
using UnityEngine;
using UnityEngine.Pool;
using Zenject;

public class PooledPrefabFactory<T, K> : IDisposable where T : Component
{
    [Inject] private DiContainer _container;
    [Inject] private GameUnitData _gameUnitData;

    private readonly IObjectPool<T> _pool;

    public PooledPrefabFactory(GameObject prefab, IBehavior<K> controller, int defaultCapacity = 32, int maxSize = 256, bool collectionCheck = true)
    {
        _pool = new ObjectPool<T>(
            createFunc: () =>
            {
                var inst = _container.InstantiatePrefabForComponent<T>(prefab);

                if(inst is IBehaviorSetter<K> behaviorSetter)
                    behaviorSetter.SetBehavior(controller);
                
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

    public T Get(Vector3 position, Quaternion rotation, Transform parent = null)
    {
        var inst = _pool.Get();
        var tr = inst.transform;
        tr.SetParent(parent, worldPositionStays: false);
        tr.SetPositionAndRotation(position, rotation);
        return inst;
    }

    public void Release(T instance) =>
        _pool.Release(instance);

    public void Prewarm(int count)
    {
        var temp = new T[count];
        for (int i = 0; i < count; i++) temp[i] = _pool.Get();
        for (int i = 0; i < count; i++) _pool.Release(temp[i]);
    }

    public void Dispose() =>
        _pool.Clear();
}