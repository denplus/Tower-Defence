using Scripts.Data.Units.Interfaces;
using Scripts.Utils;
using Scripts.View.GamePlay.Creep;
using UnityEngine;

namespace Scripts.View.GamePlay.UnitBehaviour
{
    public class SimpleCreepBehavior : IBehavior<CreepMono>
    {
        public Const.Enemy Enemy { get; } = Const.Enemy.SimpleCreep;

        private readonly PlayerCampMono _playerCamp;
        private readonly SpawnPointsMono _spawnPoints;
        private readonly IEnemyData _unitData;

        private Transform _cachedTransform;

        public SimpleCreepBehavior(PlayerCampMono playerCamp, SpawnPointsMono spawnPoints, IEnemyData unitData)
        {
            _playerCamp = playerCamp;
            _spawnPoints = spawnPoints;
            _unitData = unitData;
        }

        public void OnSpawn(CreepMono view)
        {
            _cachedTransform = view.transform;
            _cachedTransform.position = _spawnPoints.GetNextSpawnPoint();

            Vector3 dir = _playerCamp.transform.position - _cachedTransform.position;
            _cachedTransform.rotation = Quaternion.LookRotation(dir, _cachedTransform.up);
        }

        public void Tick(CreepMono view, float dt)
        {
            view.transform.position = Vector3.MoveTowards(view.transform.position, _playerCamp.transform.position, dt * _unitData.Speed);
        }

        public void OnDespawn(CreepMono view)
        {
        }
    }
}