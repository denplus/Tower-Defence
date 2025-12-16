using System.Collections.Generic;
using Scripts.Data;
using Scripts.GamePlay.Player;
using Scripts.Services.Analytics;
using Scripts.Signals_DI.Signals;
using UnityEngine;
using Zenject;

namespace Scripts.GamePlay
{
    [RequireComponent(typeof(EnemyAnimationController), typeof(Collider2D))]
    public class EnemyController : MonoBehaviour
    {
        public PatrolPath path;
        public AudioClip ouch;

        internal EnemyAnimationController Control;
        internal Collider2D Collider;
        internal AudioSource Audio;

        private PatrolPath.Mover _mover;
        private SignalBus _signalBus;
        private IAnalyticsService _analyticsService;

        private Bounds Bounds => Collider.bounds;

        [Inject]
        private void Init(SignalBus signalBus, IAnalyticsService analyticsService)
        {
            _signalBus = signalBus;
            _analyticsService = analyticsService;
        }

        private void Awake()
        {
            Control = GetComponent<EnemyAnimationController>();
            Collider = GetComponent<Collider2D>();
            Audio = GetComponent<AudioSource>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision != null && collision.gameObject.TryGetComponent(out PlayerController player))
            {
                var willHurtEnemy = player.Bounds.center.y >= Bounds.max.y;

                if (willHurtEnemy)
                {
                    _signalBus.TryFire(new EnemyDeathSignal(this));
                    _analyticsService.SendEvent(AnalyticsEventType.PlayerKillEnemy, new Dictionary<string, string> { { "Enemy", GetInstanceID().ToString() } });
                    player.Bounce(7);
                }
                else
                {
                    player.PlayerHit();
                }
            }
        }

        private void Update()
        {
            if (path != null)
            {
                if (_mover == null) _mover = path.CreateMover(Control.maxSpeed * 0.5f);
                Control.move.x = Mathf.Clamp(_mover.Position.x - transform.position.x, -1, 1);
            }
        }
    }
}