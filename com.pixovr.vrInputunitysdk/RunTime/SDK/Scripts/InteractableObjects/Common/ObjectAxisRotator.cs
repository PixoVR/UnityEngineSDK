using System.Threading;
using System.Threading.Tasks;
using PixoVR.Vrinput;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Common
{
    public class ObjectAxisRotator : MonoBehaviour
    {
        [SerializeField] private float _maxAngel;
        [SerializeField] private float _minValue;
        [SerializeField] private float _maxValue;

        [SerializeField] private bool _rotateAroundX;
        [SerializeField] private bool _rotateAroundY;
        [SerializeField] private bool _rotateAroundZ = true;

        [SerializeField] private float _maxAnimationTime;

        public float MaxAnimationTime {
            get { return _maxAnimationTime; }
            set { _maxAnimationTime = value; }
        }

        private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource(); 
        private const float AMINATION_MOVING_ACCURACY = 0.01f;
        
        public async void SetValue(float value)
        {
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = new CancellationTokenSource();

            var cancellationTokenSource = _cancellationTokenSource;

            var normalizedValue = (value - _minValue) / (_maxValue - _minValue);
            var angel = -Mathf.Lerp(0, _maxAngel, normalizedValue);
            var targetRotation = Quaternion.identity;
            targetRotation.eulerAngles = CreateTargetRotationVector(angel);
            var deriv = Quaternion.identity;

            var restRotation = Quaternion.Angle(transform.localRotation, targetRotation);
            var neededTime = _maxAnimationTime * restRotation / _maxAngel;
            
            while (restRotation > AMINATION_MOVING_ACCURACY)
            {
                if(cancellationTokenSource.IsCancellationRequested) return;
                
                transform.localRotation = QuaternionUtils.SmoothDamp(transform.localRotation, targetRotation, ref deriv, neededTime);
                restRotation = Quaternion.Angle(transform.localRotation, targetRotation);
                await Task.Yield();
            }

            transform.localRotation = targetRotation;
        }

        public float GetValue()
        {
            return 0;
        }

        private Vector3 CreateTargetRotationVector(float angel)
        {
            if (_rotateAroundX) return new Vector3(angel, 0, 0);
            
            if (_rotateAroundY) return new Vector3(0, angel,0);

            if (_rotateAroundZ) return new Vector3(0, 0, angel);
            
            return new Vector3(0, angel,0);
        }

        private void OnApplicationQuit()
        {
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
        }
    }
}