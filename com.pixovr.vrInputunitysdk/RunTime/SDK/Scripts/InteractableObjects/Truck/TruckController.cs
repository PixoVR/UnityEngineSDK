using System;
using System.Threading.Tasks;
using _Project.Scripts.InteractableObjects.Common;
using _Project.Scripts.InteractableObjects.Keys;
using PixoVR.Vrinput;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Truck
{
    public class TruckController: MonoBehaviour
    {
        [SerializeField] private Pedal _gasPedal;
        [SerializeField] private Pedal _brakePedal;
        [SerializeField] private StarterKey _starterKey;
        [SerializeField] private SceneMover _floorMover;
        [SerializeField] private ObjectAxisRotator _engineSpeedNeedle;
        [SerializeField] private ObjectAxisRotator _speedNeedle;
        [SerializeField] private AnimationCurve _startEngineSpeedNeedleCurve;
        [SerializeField] private AnimationCurve _accelerationSpeedNeedleCurve;
        [SerializeField] private AnimationCurve _brakeSpeedNeedleCurve;
        [SerializeField] private float _startEngineTime;
        [SerializeField] private float _engineSpeedDefaultValue;
        [SerializeField] private float _engineSpeedMovementValue;
        
        
        public bool IsMoving => _floorMover.IsMoving;

        private void Start()
        {
            _starterKey.OnStartEngineSuccessfully += StartTrack;

            _gasPedal.PedalPressed += () =>
            {
                Move(10, 4);
            };
            
            _brakePedal.PedalPressed += () =>
            {
                Brake(0.5f);
            };
        }

        public async void StartTrack()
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="speed">kilometers per hour</param>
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
        
        private void OnEnable()
        {
            _starterKey.OnStartEngineSuccessfully += StartTrack;
        }
        
        private void OnDisable()
        {
            _starterKey.OnStartEngineSuccessfully -= StartTrack;
        }
        
        private void OnDestroy()
        {
            _starterKey.OnStartEngineSuccessfully -= StartTrack;
        }
    }
}