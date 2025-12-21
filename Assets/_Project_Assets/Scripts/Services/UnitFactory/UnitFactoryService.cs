using System;
using System.Collections.Generic;
using Scripts.Data.Units;
using Scripts.Utils;
using UnityEngine;
using UnityEngine.Pool;
using Zenject;

namespace Scripts.Services.UnitFactory
{
    public class UnitFactoryService : IUnitFactoryService, IDisposable
    {
        [Inject] private DiContainer _container;

        private readonly IDictionary<string, IObjectPool<GameObject>> _unitMap = new Dictionary<string, IObjectPool<GameObject>>(32);

        // TODO: When game game units type will grow move to separate classes each unit type
        public UnitFactoryService(GameUnitData gameUnitData)
        {
            _unitMap.TryAdd(nameof(Const.Enemy.SimpleCreep), AddPool(gameUnitData.EnemiesData[Const.Enemy.SimpleCreep].Prefab, 64));
            _unitMap.TryAdd(nameof(Const.Enemy.HeavyCreep), AddPool(gameUnitData.EnemiesData[Const.Enemy.HeavyCreep].Prefab, 64));

            _unitMap.TryAdd(nameof(Const.Turret.SimpleTurret), AddPool(gameUnitData.TurretsData[Const.Turret.SimpleTurret].Prefab, 8));
            _unitMap.TryAdd(nameof(Const.Turret.SlowDownTurret), AddPool(gameUnitData.TurretsData[Const.Turret.SlowDownTurret].Prefab, 8));

            _unitMap.TryAdd(nameof(Const.Projectile.SimpleProjectile), AddPool(gameUnitData.ProjectilesData[Const.Projectile.SimpleProjectile].Prefab, 64));
            _unitMap.TryAdd(nameof(Const.Projectile.SlowDownProjectile), AddPool(gameUnitData.ProjectilesData[Const.Projectile.SlowDownProjectile].Prefab, 64));
        }

        public bool TrySpawnUnit<T>(string type, out T comp) where T : MonoBehaviour
        {
            if (_unitMap.TryGetValue(type, out var pool))
            {
                var inst = pool.Get();
                return inst.TryGetComponent(out comp);
            }

            comp = null;
            return false;
        }

        public bool TryRelease(string type, GameObject obj)
        {
            if (!_unitMap.TryGetValue(type, out var pool))
                return false;

            pool.Release(obj);
            return true;
        }

        public void ReleaseAll()
        {
            foreach (var pair in _unitMap) 
                pair.Value.Clear();
        }

        private IObjectPool<GameObject> AddPool(GameObject prefab, int defaultCapacity = 32, int maxSize = 128, bool collectionCheck = true)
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
                    if (inst)
                        UnityEngine.Object.Destroy(inst);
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