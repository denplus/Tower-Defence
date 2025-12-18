using System.Collections;
using Scripts.Data.Units;
using Scripts.Services.GameUnitsTypes;
using Scripts.Utils;
using Scripts.View.GamePlay.Creep;
using Scripts.View.GamePlay.Projectiles;
using Scripts.View.GamePlay.UnitFactory;
using UnityEngine;
using Zenject;

namespace Scripts.View.GamePlay
{
    public class PlayerCampMono : MonoBehaviour
    {
        [Inject] private GameUnitData _gameUnitData;
        [Inject] private IUnitFactoryService _unitFactoryService;

        private readonly WaitForSeconds _wait = new(0.25f);
        private int _enemyMask;

        private Coroutine _checkEnemiesAround;

        // private void Start()
        // {
        //     _enemyMask = LayerMask.GetMask("Enemy");
        //     
        //     if (_checkEnemiesAround != null)
        //         StopCoroutine(_checkEnemiesAround);
        //     _checkEnemiesAround = StartCoroutine(CheckEnemiesAround());
        // }
        //
        // private IEnumerator CheckEnemiesAround()
        // {
        //     while (gameObject.activeInHierarchy)
        //     {
        //         if (Physics.SphereCast(transform.position, 15f, transform.forward, out var hit, 15f, _enemyMask, QueryTriggerInteraction.Ignore))
        //         {
        //             if (hit.collider != null && TryGetComponentInParent(hit.collider.gameObject, out CreepMono creepMono))
        //             {
        //                 if (_unitFactoryService.TryGetUnit(typeof(SimpleProjectile), out ProjectileMono projectile))
        //                     projectile.Init(_unitFactoryService, _gameUnitData.ProjectilesData[Const.ProjectileTypes.Simple], creepMono.transform);
        //             }
        //         }
        //
        //         yield return _wait;
        //     }
        // }
        //
        // bool TryGetComponentInParent<T>(GameObject go, out T comp) where T : Component
        // {
        //     comp = go.GetComponentInParent<T>();
        //     return comp != null;
        // }
    }
}