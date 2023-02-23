using System;
using System.Threading.Tasks;
using _Project.Scripts.InteractableObjects.Common;
using _Project.Scripts.InteractableObjects.Keys;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Vrinput;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Truck
{
    public class TruckController: MonoBehaviour
    {
        [SerializeField] private StarterKey _starterKey;
        [SerializeField] private SceneMover _floorMover;
        [SerializeField] private ObjectAxisRotator _engineSpeedNeedle;
        [SerializeField] private ObjectAxisRotator _speedNeedle;
        [SerializeField] private Pedal _gasPedal;
        [SerializeField] private TruckDoor _truckDoor;
        [SerializeField] private Transform _engineCenter;
        [SerializeField] private AnimationCurve _startEngineSpeedNeedleCurve;
        [SerializeField] private AnimationCurve _accelerationSpeedNeedleCurve;
        [SerializeField] private AnimationCurve _brakeSpeedNeedleCurve;
        [SerializeField] private float _startEngineTime;
        [SerializeField] private float _engineSpeedDefaultValue;
        [SerializeField] private float _engineSpeedMovementValue;
        [SerializeField] private string _startEngineFx;
        [SerializeField] private string _workingEngineFx;
        [SerializeField] private string _workingOutsideEngineFx;

        public bool IsMoving => _floorMover.IsMoving;
        public bool IsEngineStarted { get; private set; }

        private AudioService _audioService;
        private AudioSource _engineAudioSource;
        private AudioSource _outsideEngineAudioSource;

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
            _starterKey.OnStartEngineSuccessfully += StartTrack;
            _truckDoor.IsOpenChanged += SetSoundsBalance;
        }

        private void Update()
        {
            if(IsEngineStarted)
                UpdateGasSound(_gasPedal.Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="speed">miles per hour</param>
        /// <param name="accelerationTime"></param>
        public async Task Move(float speed, float accelerationTime)
        {
            _floorMover.Move(speed, accelerationTime);
            
            var _engineSpeedNeedleMaxAnimationTime = _engineSpeedNeedle.MaxAnimationTime;
            _engineSpeedNeedle.MaxAnimationTime = 0;
            
            var elapsedTime = 0f;
            
            while (elapsedTime <= accelerationTime)
            {
                var ratio = elapsedTime / accelerationTime;
                var _engineSpeedValue = _engineSpeedDefaultValue 
                                        + (_engineSpeedMovementValue - _engineSpeedDefaultValue) * _accelerationSpeedNeedleCurve.Evaluate(ratio);
                _engineSpeedNeedle.SetValue(_engineSpeedValue);
                _speedNeedle.SetValue(_floorMover.CurrentSpeed / 1.6f);
                elapsedTime += Time.deltaTime;
                await Task.Yield();
            }
            
            _engineSpeedNeedle.MaxAnimationTime = _engineSpeedNeedleMaxAnimationTime;
        }

        public async Task Brake(float brakeTime)
        {
            _floorMover.Brake(brakeTime);
            
            var _engineSpeedNeedleMaxAnimationTime = _engineSpeedNeedle.MaxAnimationTime;
            _engineSpeedNeedle.MaxAnimationTime = 0;
            
            var elapsedTime = 0f;
            
            while (elapsedTime <= brakeTime)
            {
                var ratio = elapsedTime / brakeTime;
                var _engineSpeedValue = _engineSpeedDefaultValue + 
                                        (_engineSpeedMovementValue - _engineSpeedDefaultValue) * _brakeSpeedNeedleCurve.Evaluate(ratio);
                _engineSpeedNeedle.SetValue(_engineSpeedValue);
                _speedNeedle.SetValue(_floorMover.CurrentSpeed / 1.6f);
                elapsedTime += Time.deltaTime;
                await Task.Yield();
            }
            
            _engineSpeedNeedle.MaxAnimationTime = _engineSpeedNeedleMaxAnimationTime;
        }
        
        private void StartTrack()
        {
            IsEngineStarted = true;
            PlayEngineSounds();
            AnimateStartEngineNeedles();
        }
        
        private async void AnimateStartEngineNeedles()
        {
            var _engineSpeedNeedleMaxAnimationTime = _engineSpeedNeedle.MaxAnimationTime;
            _engineSpeedNeedle.MaxAnimationTime = 0;
            
            var elapsedTime = 0f;
            
            while (elapsedTime <= _startEngineTime)
            {
                var ratio = elapsedTime / _startEngineTime;
                var _engineSpeedValue = _engineSpeedDefaultValue * _startEngineSpeedNeedleCurve.Evaluate(ratio);
                _engineSpeedNeedle.SetValue(_engineSpeedValue);
                elapsedTime += Time.deltaTime;
                await Task.Yield();
            }
            
            _engineSpeedNeedle.MaxAnimationTime = _engineSpeedNeedleMaxAnimationTime;
        }


        private void PlayEngineSounds()
        {
            _engineAudioSource = _audioService.PlaySpatiallyFX(_workingEngineFx, 0, true, _engineCenter);
            _outsideEngineAudioSource = _audioService.PlaySpatiallyFX(_workingOutsideEngineFx, 0, true, _engineCenter);
            SetSoundsBalance(false);
        }

        private void SetSoundsBalance(bool isOpenDoor)
        {
            _engineAudioSource.volume = isOpenDoor ? 0f : 0.5f;
            _outsideEngineAudioSource.volume = isOpenDoor ? 1f : 0f;
        }

        private void UpdateGasSound(float gasValue)
        {
            _engineAudioSource.volume = 0.5f + gasValue * 0.5f;
            _engineAudioSource.pitch = 1f + gasValue * 1.5f;
        }

        private void OnEnable()
        {
            _starterKey.OnStartEngineSuccessfully += StartTrack;
            _truckDoor.IsOpenChanged += SetSoundsBalance;
        }
        
        private void OnDisable()
        {
            _starterKey.OnStartEngineSuccessfully -= StartTrack;
            _truckDoor.IsOpenChanged -= SetSoundsBalance;
        }
        
        private void OnDestroy()
        {
            _starterKey.OnStartEngineSuccessfully -= StartTrack;
            _truckDoor.IsOpenChanged -= SetSoundsBalance;
        }
    }
}