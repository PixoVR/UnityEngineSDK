using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Truck
{
    public class SceneMover : MonoBehaviour
    {
        [SerializeField] private Transform _floorTransform;
        [SerializeField] private Transform _directionTransform;
        [SerializeField] private AnimationCurve _accelerationCurve;
        [SerializeField] private AnimationCurve _brakeCurve;
        [SerializeField] private float _maxMovingDistance;
        [SerializeField] private float _delayBeforeBackingToInitPositionAfterStop;
        

        public bool IsMoving { get; private set; }
        public float CurrentSpeed { get; private set; }
        
        private CancellationTokenSource _cancellationTokenSource = new();

        private Vector3 _initialPosition;
        
        private void Awake()
        {
            _initialPosition = _floorTransform.position;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="speed">kilometers per hour</param>
        /// <param name="accelerationTime"></param>
        public async Task Move(float speed, float accelerationTime)
        {
            //SetStatic(false);
            IsMoving = true;
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = new CancellationTokenSource();

            var cancellationTokenSource = _cancellationTokenSource;
            var convertedSpeed = GetMetersPerSecond(speed); 
            var elapsedTime = 0f;
            
            while (!cancellationTokenSource.IsCancellationRequested && elapsedTime <= accelerationTime)
            {
                if(NeedRearrangeToInitPosition())
                    RearrangeToInitPosition();
                
                var ratio = elapsedTime / accelerationTime;
                CurrentSpeed = convertedSpeed * _accelerationCurve.Evaluate(ratio);
                Move(CurrentSpeed);
                elapsedTime += Time.deltaTime;
                await Task.Yield();
            }

            CurrentSpeed = convertedSpeed;
            
            while (!cancellationTokenSource.IsCancellationRequested)
            {
                if(NeedRearrangeToInitPosition())
                    RearrangeToInitPosition();
                
                Move(CurrentSpeed);
                await Task.Yield();
            }
        }

        public async Task Brake(float brakeTime)
        {
            IsMoving = false;
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = new CancellationTokenSource();

            var cancellationTokenSource = _cancellationTokenSource;
            
            var elapsedTime = 0f;

            var initSpeed = CurrentSpeed;
            
            while (!cancellationTokenSource.IsCancellationRequested && elapsedTime <= brakeTime)
            {
                if(NeedRearrangeToInitPosition())
                    RearrangeToInitPosition();
                
                var ratio = elapsedTime / brakeTime;
                CurrentSpeed = initSpeed * _brakeCurve.Evaluate(ratio);
                Move(CurrentSpeed);
                elapsedTime += Time.deltaTime;
                await Task.Yield();
            }

            CurrentSpeed = 0;

            await Task.Delay(TimeSpan.FromSeconds(_delayBeforeBackingToInitPositionAfterStop), cancellationTokenSource.Token);
            _floorTransform.position = _initialPosition;
        }

        private float GetMetersPerSecond(float speed)
        {
            return speed * 1000 / 3600;
        }

        private void Move(float speed)
        {
            _floorTransform.position += -_directionTransform.forward * Time.deltaTime * speed;
        }

        private bool NeedRearrangeToInitPosition()
        {
            return Vector3.Distance(_floorTransform.position, _initialPosition) > _maxMovingDistance;
        }

        private void RearrangeToInitPosition()
        {
            _floorTransform.position = _initialPosition;
        }

        private void OnApplicationQuit()
        {
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
        }
    }
}