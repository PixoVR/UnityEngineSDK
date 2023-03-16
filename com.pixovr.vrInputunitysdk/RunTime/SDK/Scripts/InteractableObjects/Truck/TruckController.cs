using System;
using System.Threading.Tasks;
using _Project.Scripts.InteractableObjects.Common;
using _Project.Scripts.InteractableObjects.Keys;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Vrinput;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Project.Scripts.InteractableObjects.Truck
{
    public class TruckController: MonoBehaviour
    {
        [SerializeField] private StarterKey _starterKey;
        [SerializeField] private SceneMover _floorMover;
        [FormerlySerializedAs("_engineSpeedNeedle")] 
        [SerializeField] private ObjectAxisRotator _engineTachometerNeedle;
        [SerializeField] private ObjectAxisRotator _speedNeedle;
        [SerializeField] private AnimationCurve _startEngineSpeedNeedleCurve;
        [SerializeField] private AnimationCurve _accelerationSpeedNeedleCurve;
        [SerializeField] private AnimationCurve _brakeSpeedNeedleCurve;
        [SerializeField] private float _startEngineTime;
        [FormerlySerializedAs("_engineSpeedDefaultValue")] 
        [SerializeField] private float _engineOnTachometerValue;
        [FormerlySerializedAs("_engineSpeedMovementValue")] 
        [SerializeField] private float _engineMovementTachometerValue;

        public bool IsMoving => _floorMover.IsMoving;

        private void Start()
        {
            _starterKey.OnStartEngineSuccessfully += StartTruck;
        }
        
        private void OnDestroy()
        {
            _starterKey.OnStartEngineSuccessfully -= StartTruck;
        }
        
        public async void StartTruck()
        {
            if(!_starterKey.IsEngineWorking) return;
            
            var _engineSpeedNeedleMaxAnimationTime = _engineTachometerNeedle.MaxAnimationTime;
            _engineTachometerNeedle.MaxAnimationTime = 0;
            
            var elapsedTime = 0f;
            
            while (elapsedTime <= _startEngineTime)
            {
                var ratio = elapsedTime / _startEngineTime;
                var _engineSpeedValue = _engineOnTachometerValue * _startEngineSpeedNeedleCurve.Evaluate(ratio);
                _engineTachometerNeedle.SetValue(_engineSpeedValue);
                elapsedTime += Time.deltaTime;
                await Task.Yield();
            }
            
            _engineTachometerNeedle.MaxAnimationTime = _engineSpeedNeedleMaxAnimationTime;
        }
        
        public async void TachometerNeedleRiseUp()
        {
            if(!_starterKey.IsEngineWorking) return;
            
            _engineTachometerNeedle.SetValue(_engineMovementTachometerValue);
        }
        
        public void TachometerNeedleGoDown()
        {
            if(!_starterKey.IsEngineWorking) return;
            
            _engineTachometerNeedle.SetValue(_engineOnTachometerValue);
        }
        

        /// <summary>
        /// 
        /// </summary>
        /// <param name="speed">miles per hour</param>
        /// <param name="accelerationTime"></param>
        public async Task Move(float speed, float accelerationTime)
        {
            if(!_starterKey.IsEngineWorking) return;
            
            _floorMover.Move(speed, accelerationTime);
            
            var _engineSpeedNeedleMaxAnimationTime = _engineTachometerNeedle.MaxAnimationTime;
            _engineTachometerNeedle.MaxAnimationTime = 0;
            
            var elapsedTime = 0f;
            
            while (elapsedTime <= accelerationTime)
            {
                var ratio = elapsedTime / accelerationTime;
                var _engineSpeedValue = _engineOnTachometerValue 
                                        + (_engineMovementTachometerValue - _engineOnTachometerValue) * _accelerationSpeedNeedleCurve.Evaluate(ratio);
                _engineTachometerNeedle.SetValue(_engineSpeedValue);
                _speedNeedle.SetValue(_floorMover.CurrentSpeed * 3f);
                elapsedTime += Time.deltaTime;
                await Task.Yield();
            }
            
            _engineTachometerNeedle.MaxAnimationTime = _engineSpeedNeedleMaxAnimationTime;
        }

        public async Task Brake(float brakeTime)
        {
            if(!_starterKey.IsEngineWorking) return;
            
            _floorMover.Brake(brakeTime);
            
            var _engineSpeedNeedleMaxAnimationTime = _engineTachometerNeedle.MaxAnimationTime;
            _engineTachometerNeedle.MaxAnimationTime = 0;
            
            var elapsedTime = 0f;
            
            while (elapsedTime <= brakeTime)
            {
                var ratio = elapsedTime / brakeTime;
                var _engineSpeedValue = _engineOnTachometerValue + 
                                        (_engineMovementTachometerValue - _engineOnTachometerValue) * _brakeSpeedNeedleCurve.Evaluate(ratio);
                _engineTachometerNeedle.SetValue(_engineSpeedValue);
                _speedNeedle.SetValue(_floorMover.CurrentSpeed / 1.6f);
                elapsedTime += Time.deltaTime;
                await Task.Yield();
            }
            
            _engineTachometerNeedle.MaxAnimationTime = _engineSpeedNeedleMaxAnimationTime;
        }
    }
}