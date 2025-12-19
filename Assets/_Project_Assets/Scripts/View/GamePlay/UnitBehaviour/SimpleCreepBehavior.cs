using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Scripts.Data.Units.Interfaces;
using Scripts.Utils;
using Scripts.View.GamePlay.Creep;
using UnityEngine;

namespace Scripts.View.GamePlay.UnitBehaviour
{
    public class SimpleCreepBehavior : IBehavior<CreepMono>
    {
        public Const.Enemy EnemyType => Const.Enemy.SimpleCreep;

        private readonly PlayerCampMono _playerCamp;
        private readonly SpawnPointsMono _spawnPoints;
        private readonly IEnemyData _unitData;
        private readonly CancellationTokenSource _ct = new();

        private Transform _cachedTransform;
        private bool _isHitting;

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
            const float interactionDistance = 2.5f;
            float distanceToPlayer = Vector3.Distance(view.transform.position, _playerCamp.transform.position);

            // Move
            if (distanceToPlayer > interactionDistance)
                view.transform.position = Vector3.MoveTowards(view.transform.position, _playerCamp.transform.position, dt * _unitData.MoveSpeed);

            // Attack
            if (_isHitting == false && distanceToPlayer < interactionDistance + 0.25f)
                TryHitPlayerCamp().Forget();
        }

        private async UniTask TryHitPlayerCamp()
        {
            _isHitting = true;
            _playerCamp.TakeDamage(_unitData.AttackPower);

            await UniTask.Delay(TimeSpan.FromSeconds(_unitData.AttackSpeed), cancellationToken: _ct.Token);
            _isHitting = false;
        }

        public void OnDespawn(CreepMono view)
        {
            _ct.Cancel();
            _ct.Dispose();
        }
    }
}