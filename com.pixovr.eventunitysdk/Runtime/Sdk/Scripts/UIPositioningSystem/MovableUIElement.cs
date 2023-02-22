using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PixoVR.Event.Utils;
using UnityEngine;

namespace Scripts.UI.UIPositioningSystem
{
    public class MovableUIElement : MonoBehaviour, IMovableUIElement
    {
        [SerializeField] private Transform _cameraAxisTransform;
        [SerializeField] private Transform _observableMovingTransform;
        [SerializeField] private Transform _borderPosition;
        [SerializeField] private RotationDirection _rotationDirection;
        [SerializeField] private float _targetAngel;
        [SerializeField] private float _movingSpeed;

        private const float MARGIN_OF_ROTATION_ANGEL = 0.5f;

        private readonly List<IControlPointSignal> _controlPointSignals = new();
        private CancellationTokenSource _cancellationTokenSource = new();

        private Vector3 _previousPosition;
        
        private float TargetAngel =>
            _rotationDirection == RotationDirection.Left
                ? _targetAngel < 0 ? _targetAngel : _targetAngel * -1
                : _targetAngel > 0
                    ? _targetAngel
                    : _targetAngel * -1;

        private void Start()
        {
            _previousPosition = _observableMovingTransform.position;
            RotateToAngel(_targetAngel, _cancellationTokenSource.Token);
        }

        private void Update()
        {
            if (_previousPosition != _observableMovingTransform.position)
            {
                var rotationAngel = GetTargetAngel();
                RotateToAngel(rotationAngel, _cancellationTokenSource.Token);
            }
            
            _previousPosition = _observableMovingTransform.position;
        }

        public void ProcessIntersection(IControlPointSignal controlPointSignal)
        {
            if(_controlPointSignals.Any(x => x.ObserveTransform == controlPointSignal.ObserveTransform))
                return;
            
            DestroyCancellationTokenSource();
            _cancellationTokenSource = new CancellationTokenSource();

            AddControlPoint(controlPointSignal);

            var rotationAngel = GetTargetAngel();
            RotateToAngel(rotationAngel, _cancellationTokenSource.Token);
        }

        private float GetTargetAngel()
        {
            if (!_controlPointSignals.Any())
                return TargetAngel;

            var nearestPointAngel = 0f;
            
            foreach (var controlPoint in _controlPointSignals)
            {
                var pointAngel = CalculatePointAngel(controlPoint.ObserveTransform.position);

                nearestPointAngel = _rotationDirection == RotationDirection.Left
                    ? pointAngel < nearestPointAngel ? pointAngel : nearestPointAngel
                    : pointAngel > nearestPointAngel ? pointAngel : nearestPointAngel;
            }

            if ((_rotationDirection == RotationDirection.Left && nearestPointAngel > 0)
                && (_rotationDirection == RotationDirection.Right && nearestPointAngel < 0))
                return TargetAngel;
            
            var angelBetweenCenterAndBorder = CalculateAngelBetweenCenterAndBorder(transform.position, _borderPosition.position);

            var resultCenterPosition = Mathf.Abs(nearestPointAngel) + angelBetweenCenterAndBorder;

            return resultCenterPosition < Mathf.Abs(_targetAngel)
                ? TargetAngel
                : Mathf.Sign(TargetAngel) * (resultCenterPosition + MARGIN_OF_ROTATION_ANGEL);
        }

        private float CalculateAngelBetweenCenterAndBorder(Vector3 centerPosition, Vector3 borderPosition)
        {
            var centerDirectionVector = GetDirection(centerPosition);
            var borderDirectionVector = GetDirection(borderPosition);

            return Vector3.Angle(borderDirectionVector, centerDirectionVector);
        }

        private float CalculatePointAngel(Vector3 point)
        {
            var directionVector = GetDirection(point);
            var pointAngel = Vector3.SignedAngle(_cameraAxisTransform.forward.ProjectionToXZPlane(), directionVector, Vector3.up);
            return pointAngel;
        }

        private Vector3 GetDirection(Vector3 position)
        {
            return (position - _cameraAxisTransform.position).normalized.ProjectionToXZPlane();
        }

        private void AddControlPoint(IControlPointSignal controlPointSignal)
        {
            _controlPointSignals.Add(controlPointSignal);
            controlPointSignal.OnDeactivate += ProcessControlPointDeactivating;
        }

        private void ProcessControlPointDeactivating(IControlPointSignal controlPointSignal)
        {
            controlPointSignal.OnDeactivate -= ProcessControlPointDeactivating;
            _controlPointSignals.Remove(controlPointSignal);
        }
        
        private async void RotateToAngel(CancellationToken token)
        {
            transform.LookAt(_cameraAxisTransform);
            var currentAngel = CalculatePointAngel(transform.position);
            
            var totalRotationAngel = _targetAngel - currentAngel;
            var rotationAngel = 0f;
            var previousRotationAngel = 0f;
            
            while (Mathf.Abs(totalRotationAngel - rotationAngel) > 0.01f)
            {
                await Task.Yield();
                
                if(token.IsCancellationRequested)
                    return;

                rotationAngel = Mathf.LerpAngle(rotationAngel, totalRotationAngel, _movingSpeed * Time.deltaTime);
                transform.RotateAround(_cameraAxisTransform.position, Vector3.up, rotationAngel - previousRotationAngel);
                previousRotationAngel = rotationAngel;
            }
        }
        
        private void RotateToAngel(float targetAngel, CancellationToken token)
        {
            transform.LookAt(_cameraAxisTransform);
            var directionVector = (transform.position - _cameraAxisTransform.position).normalized.ProjectionToXZPlane();
            var currentAngel = Vector3.SignedAngle(_cameraAxisTransform.forward.ProjectionToXZPlane(), directionVector, Vector3.up);
            var rotationAngel = targetAngel - currentAngel;
            
            transform.RotateAround(_cameraAxisTransform.position, Vector3.up, rotationAngel);
        }

        private void OnDestroy()
        {
            DestroyCancellationTokenSource();
        }

        private void DestroyCancellationTokenSource()
        {
            if(_cancellationTokenSource.IsCancellationRequested)
                _cancellationTokenSource.Cancel();
            
            _cancellationTokenSource.Dispose();
        }
    }

    public enum RotationDirection
    {
        Left,
        Right
    }
}