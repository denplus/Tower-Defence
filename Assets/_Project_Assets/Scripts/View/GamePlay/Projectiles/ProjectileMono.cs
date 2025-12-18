using Scripts.Data.Units;
using Scripts.Services.GameUnitsTypes;
using Scripts.View.GamePlay.Creep;
using Scripts.View.GamePlay.UnitFactory;
using UnityEngine;

namespace Scripts.View.GamePlay.Projectiles
{
    public class ProjectileMono : MonoBehaviour
    {
        private Coroutine _coroutine;
        private IUnitFactoryService _unitFactoryService;
        private ProjectileData _projectileData;
        private Transform _destination;

        public void Init(IUnitFactoryService unitFactoryService, ProjectileData projectileData, Transform destination)
        {
            _unitFactoryService = unitFactoryService;
            _projectileData = projectileData;
            _destination = destination;
        }

        // private void Update()
        // {
        //     Vector3 direction = _destination.position - transform.position;
        //     if (Physics.Raycast(transform.position, direction, out RaycastHit hit, 3f))
        //     {
        //         if (hit.collider != null && hit.collider.TryGetComponent(out CreepMono creepMono))
        //         {
        //             Debug.Log(creepMono.gameObject.name);
        //             _unitFactoryService.Release(typeof(SimpleProjectile), gameObject);
        //         }
        //     }
        //     else
        //     {
        //         transform.position += direction * Time.deltaTime * _projectileData.Speed;
        //     }
        // }
    }
}