using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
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

        public float CurrentValue { get; private set; }

        private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource(); 
        private const float AMINATION_MOVING_ACCURACY = 0.01f;

        private void Awake()
        {
            CurrentValue = _minValue;
        }

        public async void SetValue(float value, List<ValueAction> valueActions = null)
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

            //var restRotation = Quaternion.Angle(transform.localRotation, targetRotation);
            //var neededTime = _maxAnimationTime * restRotation / _maxAngel;

            var previousValue = CurrentValue;
            List<ValueAction> restValueActions = new List<ValueAction>();

            if (valueActions != null)
                restValueActions.AddRange(valueActions);

            float startTime = Time.timeSinceLevelLoad;
            var startRotation = transform.localRotation;
            while (Time.timeSinceLevelLoad - startTime < _maxAnimationTime)
            {
                if (cancellationTokenSource.IsCancellationRequested) return;

                transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, (Time.timeSinceLevelLoad - startTime) / _maxAnimationTime);
                // transform.localRotation = QuaternionUtils.SmoothDamp(transform.localRotation, targetRotation, ref deriv, neededTime);
                //restRotation = Quaternion.Angle(transform.localRotation, targetRotation);
                await Task.Yield();

                var currentRotationAngel = GetCurrentRotationAngel();
                var currentNormalizedValue = currentRotationAngel / _maxAngel;
                previousValue = CurrentValue;
                CurrentValue = (_maxValue - _minValue) * currentNormalizedValue + _minValue;

                if (valueActions != null)
                    restValueActions = GenerateValueActionEvents(CurrentValue, previousValue, restValueActions);
            }

            CurrentValue = value;
            transform.localRotation = targetRotation;

            if (valueActions != null)
                restValueActions = GenerateValueActionEvents(CurrentValue, previousValue, restValueActions);
        }

        private float GetCurrentRotationAngel()
        {
            var initRotation = Quaternion.identity;
            initRotation.eulerAngles = new Vector3(0, 0, 0);
            return Quaternion.Angle(transform.localRotation, initRotation);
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

        private List<ValueAction> GenerateValueActionEvents(float currentValue, float previousValue, List<ValueAction> restValueActions)
        {
            var notGeneratedActions = new List<ValueAction>();
            
            foreach (var valueAction in restValueActions)
            {
                if (currentValue > previousValue)
                {
                    if (valueAction.Value <= currentValue && valueAction.Value > previousValue)
                    {
                        valueAction.Action?.Invoke();
                    }
                    else
                    {
                        notGeneratedActions.Add(valueAction);
                    }
                }
                else
                {
                    if (valueAction.Value > currentValue && valueAction.Value <= previousValue)
                    {
                        valueAction.Action?.Invoke();
                    }
                    else
                    {
                        notGeneratedActions.Add(valueAction);
                    }
                }
            }

            return notGeneratedActions;
        }
    }
    
    public class ValueAction
    {
        public readonly float Value;
        public readonly Action Action;

        public ValueAction(float value, Action action)
        {
            Value = value;
            Action = action;
        }
    }
}