using System.Collections.Generic;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Scripts.Data;
using Scripts.Data.Saves;
using Scripts.GamePlay.Input;
using Scripts.Services.Analytics;
using Scripts.Services.Interfaces;
using Scripts.Signals_DI.Signals;
using Scripts.Utils;
using Scripts.View.View;
using UnityEngine;
using Zenject;

namespace Scripts.GamePlay.Player
{
    [RequireComponent(typeof(PlayerHealth), typeof(Collider2D))]
    public class PlayerController : KinematicObject
    {
        [field: SerializeField] public PlayerAnimator PlayerAnimator { get; private set; }
        [field: SerializeField] public PlayerHealth PlayerHealth { get; private set; }
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private PlayerAudio playerAudio;

        private readonly int _grounded = Animator.StringToHash("grounded");
        private readonly int _velocityX = Animator.StringToHash("velocityX");
        private readonly int _hurt = Animator.StringToHash("hurt");
        private readonly int _dead = Animator.StringToHash("dead");
        private readonly int _victory = Animator.StringToHash("victory");

        private bool _stopJump;
        private bool _jump;
        private bool _doDoubleJump;
        private bool _doSpeedIncrease;
        private Vector2 _move;
        private bool _controlEnabled = true;
        private JumpState _jumpState = JumpState.Grounded;

        private Collider2D _collider2d;
        private IPlayerControlData _playerControlData;
        private Transform _spawnPoint;
        private CinemachineVirtualCamera _cineMachineVirtualCamera;
        private IInputProvider _inputProvider;
        private ISceneService _sceneService;
        private IPersistentService _persistentService;
        private IStatsService _statsService;
        private SignalBus _signalBus;
        private IAnalyticsService _analyticsService;

        public Bounds Bounds => _collider2d.bounds;

        [Inject]
        private void Init(IPlayerControlData playerControlData, CinemachineVirtualCamera cineMachineVirtualCamera, Transform spawnPoint, IInputProvider inputProvider,
            ISceneService sceneService, IPersistentService persistentService, IStatsService statsService, SignalBus signalBus, IAnalyticsService analyticsService)
        {
            _playerControlData = playerControlData;
            _cineMachineVirtualCamera = cineMachineVirtualCamera;
            _spawnPoint = spawnPoint;
            _inputProvider = inputProvider;
            _sceneService = sceneService;
            _persistentService = persistentService;
            _statsService = statsService;
            _analyticsService = analyticsService;

            _collider2d = GetComponent<Collider2D>();

            inputProvider.DoubleJump += InputProviderOnDoubleJump;
            inputProvider.SpeedIncrease += InputProviderOnSpeedIncrease;

            _signalBus = signalBus;

            _signalBus.Subscribe<OpenDialogSignal>(OnOpenDialogSignal);
        }

        protected override void Update()
        {
            if (_controlEnabled)
            {
                _move.x = _inputProvider.GetMove();

                if (_jumpState == JumpState.Grounded && _inputProvider.GetJumpStateDown())
                {
                    _jumpState = JumpState.PrepareToJump;
                }
                else if (_inputProvider.GetJumpStateUp())
                {
                    _stopJump = true;
                }
            }
            else
            {
                _move.x = 0;
            }

            UpdateJumpState();
            base.Update();
        }

        private void UpdateJumpState()
        {
            _jump = false;
            switch (_jumpState)
            {
                case JumpState.PrepareToJump:
                    _jumpState = JumpState.Jumping;
                    _jump = true;
                    _stopJump = false;
                    break;
                case JumpState.Jumping:
                    if (!IsGrounded)
                    {
                        playerAudio.PlayJump();
                        _jumpState = JumpState.InFlight;
                    }

                    break;
                case JumpState.InFlight:
                    if (IsGrounded)
                    {
                        _jumpState = JumpState.Landed;
                    }

                    break;
                case JumpState.Landed:
                    _jumpState = JumpState.Grounded;
                    break;
            }
        }

        protected override void ComputeVelocity()
        {
            if (_jump && IsGrounded)
            {
                var jumpPower = _doDoubleJump
                    ? _playerControlData.JumpTakeOffSpeed * _playerControlData.JumpModifier
                    : _playerControlData.JumpTakeOffSpeed;

                velocity.y = jumpPower;
                _jump = false;
                _doDoubleJump = false;
            }
            else if (_stopJump)
            {
                _stopJump = false;
                if (velocity.y > 0)
                {
                    velocity.y *= _playerControlData.JumpDeceleration * JumpIncreaseValue();
                }
            }

            spriteRenderer.flipX = _move.x switch
            {
                > 0.01f => false,
                < -0.01f => true,
                _ => spriteRenderer.flipX
            };

            PlayerAnimator.PlayBool(_grounded, IsGrounded);
            PlayerAnimator.PlayFloat(_velocityX, Mathf.Abs(velocity.x) / _playerControlData.DefaultSpeed);

            var additionalSpeed = _doSpeedIncrease ? _playerControlData.RunModifier : 1f;
            targetVelocity = _move * (_playerControlData.DefaultSpeed * additionalSpeed);
        }

        private void OnOpenDialogSignal(OpenDialogSignal signal)
        {
            if (signal.Dialog is GameSettingsPopup or GameCongratulationsPopup)
            {
                _controlEnabled = !signal.IsOpen;
            }
        }

        public async void PlayerHit()
        {
            PlayerHealth.ChangeHealth(-1);

            if (PlayerHealth.IsAlive)
            {
                _cineMachineVirtualCamera.m_Follow = null;
                _cineMachineVirtualCamera.m_LookAt = null;
                _controlEnabled = false;

                playerAudio.PlayHit();
                PlayerAnimator.PlayTrigger(_hurt);
                PlayerAnimator.PlayBool(_dead, true);
                playerAudio.PlayRespawn();

                await UniTask.WaitForSeconds(0.5f);

                Teleport(_spawnPoint.transform.position);
                _jumpState = JumpState.Grounded;
                PlayerAnimator.PlayBool(_dead, false);
                _cineMachineVirtualCamera.m_Follow = transform;
                _cineMachineVirtualCamera.m_LookAt = transform;
                
                _controlEnabled = true;
            }
            else
            {
                _analyticsService.SendEvent(AnalyticsEventType.PlayerDied, new Dictionary<string, string> { { "Died", "1" } });

                _persistentService.Save(new SavePlayerStatsData
                {
                    Distance = _statsService.DistancePassed,
                    Diamonds = _statsService.DiamondsCollected,
                    Lives = _statsService.LivesUsed
                });

                _sceneService.LoadSceneWithUnity(Const.SceneNames.Scenes.Lobby);
            }
        }

        public void PlayWin()
        {
            PlayerAnimator.PlayTrigger(_victory);
            _controlEnabled = false;
        }

        private void InputProviderOnSpeedIncrease(bool isSpeedIncrease)
        {
            _doSpeedIncrease = isSpeedIncrease;
        }

        private void InputProviderOnDoubleJump()
        {
            if (_jumpState == JumpState.Grounded)
            {
                _jumpState = JumpState.PrepareToJump;
                _doDoubleJump = true;
            }
        }

        private float JumpIncreaseValue()
        {
            return _playerControlData.JumpModifier;
        }

        private void OnDestroy()
        {
            _signalBus.TryUnsubscribe<OpenDialogSignal>(OnOpenDialogSignal);

            _inputProvider.DoubleJump -= InputProviderOnDoubleJump;
            _inputProvider.SpeedIncrease -= InputProviderOnSpeedIncrease;
        }
    }
}