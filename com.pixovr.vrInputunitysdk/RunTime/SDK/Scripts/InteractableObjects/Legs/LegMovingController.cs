using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PixoVR.Vrinput;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Legs
{
    public class LegMovingController : MonoBehaviour
    {
        [SerializeField] private Transform _rootTransforms;
        [SerializeField] private List<Transform> _targetsTransforms;
        [SerializeField] private Transform _rotationTransform;
        [SerializeField] private MeshRenderer _meshRenderer;
        [SerializeField] private float _maxMovingHeight;
        [SerializeField] private AnimationCurve _heightMovingCurve;
        [SerializeField] private float _maxSwitchingHeight;
        [SerializeField] private float _maxSwitchingDepth;
        [SerializeField] private AnimationCurve _heightSwitchingCurve; 
        [SerializeField] private AnimationCurve _depthSwitchingCurve;

        private Vector3 _basePosition;
        private Quaternion _baseRotation;
        private int? _currentTargetIndex;

        private CancellationTokenSource _cancellationTokenSource = new();
        private const float AMINATION_MOVING_ACCURACY = 0.01f;

        private void Start()
        {
            _basePosition = transform.position;
            _baseRotation = _rotationTransform.rotation;
            // SetVisible(false);
        }

        public void SetVisible(bool isVisible)
        {
            _meshRenderer.enabled = isVisible;
        }

        public async Task MoveToTarget(int targetIndex, float movingTime)
        {
            if (targetIndex < 0) throw new Exception("target index can't be less than 0");
            
            if(targetIndex >= _targetsTransforms.Count) 
                throw new Exception("target index can't be more than _targetsTransforms length");

            if (_currentTargetIndex.HasValue && _currentTargetIndex.Value == targetIndex)
                return;
            
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = new CancellationTokenSource();

            if (!_currentTargetIndex.HasValue)
                await MoveToTransform(_targetsTransforms[targetIndex].position, _targetsTransforms[targetIndex].rotation,
                    movingTime, _cancellationTokenSource.Token);
            else
                await SwitchToTransform(_targetsTransforms[targetIndex].position, _targetsTransforms[targetIndex].rotation,
                    movingTime, _cancellationTokenSource.Token); 
            
            transform.parent = _targetsTransforms[targetIndex];
            _currentTargetIndex = targetIndex;
        }

        public async Task BackToInitial(float movingTime)
        {
            if (!_currentTargetIndex.HasValue)
                return;
            
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = new CancellationTokenSource();
            await MoveToTransform(_basePosition, _baseRotation, movingTime, _cancellationTokenSource.Token);
            transform.parent = _rootTransforms;
            _currentTargetIndex = null;
        }

        private async Task MoveToTransform(Vector3 targetPosition, Quaternion targetRotation, float movingTime, CancellationToken token)
        {
            var distance = Single.MaxValue;
            var restRotation = Single.MaxValue;
            var elapsedTime = 0f;
            var initPosition = transform.position;
            var velocity = Vector3.zero;
            var deriv = Quaternion.identity;
            var notCurvedPosition = initPosition;
            float maxDistance = Vector3.Distance(transform.position, targetPosition);
            
            while (distance > AMINATION_MOVING_ACCURACY && restRotation > AMINATION_MOVING_ACCURACY)
            {
                if(token.IsCancellationRequested) return;
                
                var newNotCurvedPosition = Vector3.SmoothDamp(notCurvedPosition, targetPosition, ref velocity, movingTime);
                notCurvedPosition = newNotCurvedPosition;
                
                var ratio = Vector3.Distance(newNotCurvedPosition, targetPosition) / maxDistance;
                newNotCurvedPosition += transform.up * _heightMovingCurve.Evaluate(ratio) * _maxMovingHeight;
                
                transform.position = newNotCurvedPosition;
               
                _rotationTransform.rotation = QuaternionUtils.SmoothDamp(_rotationTransform.rotation, targetRotation, ref deriv, movingTime);
                
                elapsedTime += Time.deltaTime;
                
                distance = Vector3.Distance(transform.position, targetPosition);
                restRotation = Quaternion.Angle(_rotationTransform.rotation, targetRotation);
                await Task.Yield();
            }

            transform.position = targetPosition;
            _rotationTransform.rotation = targetRotation;
        }
        
        private async Task SwitchToTransform(Vector3 targetPosition, Quaternion targetRotation, float movingTime, CancellationToken token)
        {
            var distance = Single.MaxValue;
            var restRotation = Single.MaxValue;
            var elapsedTime = 0f;
            var initPosition = transform.position;
            var velocity = Vector3.zero;
            var deriv = Quaternion.identity;
            var notCurvedPosition = initPosition;
            float maxDistance = Vector3.Distance(transform.position, targetPosition);
            
            while (distance > AMINATION_MOVING_ACCURACY && restRotation > AMINATION_MOVING_ACCURACY)
            {
                if(token.IsCancellationRequested) return;
                
                var newNotCurvedPosition = Vector3.SmoothDamp(notCurvedPosition, targetPosition, ref velocity, movingTime);
                notCurvedPosition = newNotCurvedPosition;
                
                var ratio = Vector3.Distance(newNotCurvedPosition, targetPosition) / maxDistance;
                newNotCurvedPosition += transform.up * _heightSwitchingCurve.Evaluate(ratio) * _maxSwitchingHeight;
                newNotCurvedPosition += transform.forward * _depthSwitchingCurve.Evaluate(ratio) * _maxSwitchingDepth;
                
                transform.position = newNotCurvedPosition;

                _rotationTransform.rotation = QuaternionUtils.SmoothDamp(_rotationTransform.rotation, targetRotation, ref deriv, movingTime);
                
                elapsedTime += Time.deltaTime;
                
                distance = Vector3.Distance(transform.position, targetPosition);
                restRotation = Quaternion.Angle(_rotationTransform.rotation, targetRotation);
                await Task.Yield();
            }

            transform.position = targetPosition;
            _rotationTransform.rotation = targetRotation;
        }
        
        private void OnApplicationQuit()
        {
            if(!_cancellationTokenSource.IsCancellationRequested)
                _cancellationTokenSource.Cancel();
            
            _cancellationTokenSource.Dispose();
        }
    }
}