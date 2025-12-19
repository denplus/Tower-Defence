using Scripts.View.GamePlay.Health;
using Scripts.View.GamePlay.UnitBehaviour;
using Scripts.View.GamePlay.UnitFactory;
using UnityEngine;
using Zenject;

namespace Scripts.View.GamePlay.Creep
{
    [RequireComponent(typeof(HealthUnitMono))]
    public class CreepMono : MonoBehaviour
    {
        [SerializeField] private HealthUnitMono _healthUnit;
        
        [Inject] private IUnitFactoryService _unitFactoryService;
       
        private IBehavior<CreepMono> _behavior;

        public void HitAttack(int damage)
        {
            if (_healthUnit.TryReduceHealth(damage)) 
                _unitFactoryService.Release(_behavior.Enemy.ToString(), gameObject);
        }

        public void SetHealth(int maxHealth) =>
            _healthUnit.Init(maxHealth);

        public void SetBehavior(IBehavior<CreepMono> behavior)
        {
            _behavior = behavior;
            _behavior.OnSpawn(this);
        }

        private void Update() =>
            _behavior?.Tick(this, Time.deltaTime);

        private void OnDisable() =>
            _behavior?.OnDespawn(this);

      
    }
}