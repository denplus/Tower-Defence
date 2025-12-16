using System.Collections.Generic;
using Scripts.Data;
using Scripts.GamePlay.Player;
using Scripts.Services.Analytics;
using Scripts.Services.Interfaces;
using Scripts.Signals_DI.Signals;
using UnityEngine;
using Zenject;

namespace Scripts.GamePlay
{
    [RequireComponent(typeof(Collider2D))]
    public class TokenInstance : MonoBehaviour
    {
        public AudioClip tokenCollectAudio;

        [Tooltip("If true, animation will start at a random position in the sequence.")]
        public bool randomAnimationStartTime = false;

        [Tooltip("List of frames that make up the animation.")]
        public Sprite[] idleAnimation, collectedAnimation;

        internal Sprite[] sprites = new Sprite[0];

        internal SpriteRenderer _renderer;

        //active frame in animation, updated by the controller.
        internal int frame = 0;
        internal bool collected = false;

        private TokenController _controller;
        private SignalBus _signalBus;
        private IAnalyticsService _analyticsService;
        private ISettingsProvider _settingsProvider;

        [Inject]
        private void Init(TokenController controller, SignalBus signalBus, IAnalyticsService analyticsService, ISettingsProvider settingsProvider)
        {
            _controller = controller;
            _signalBus = signalBus;
            _analyticsService = analyticsService;
            _settingsProvider = settingsProvider;
        }

        void Awake()
        {
            _controller.RegisterToken(this);

            _renderer = GetComponent<SpriteRenderer>();
            if (randomAnimationStartTime)
                frame = Random.Range(0, sprites.Length);
            sprites = idleAnimation;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other && other.gameObject.TryGetComponent(out PlayerController _))
            {
                if (collected)
                    return;

                //disable the gameObject and remove it from the controller update list.
                frame = 0;
                sprites = collectedAnimation;
                if (_controller != null)
                    collected = true;

                _signalBus.TryFire<PlayerDiamondsCollectSignal>();
                _analyticsService.SendEvent(AnalyticsEventType.PlayerCollectDiamond, new Dictionary<string, string>{{"Diamond", "1"}});

                if(_settingsProvider.IsSoundOn)
                    AudioSource.PlayClipAtPoint(tokenCollectAudio, transform.position);
            }
        }
    }
}