using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using PixoVR.Vrinput;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Keys
{
    public class StarterKey : MonoBehaviour
    {
        [SerializeField] private GameObject _key;
        [SerializeField] private GameObject _starter;
        [SerializeField] private PhysicsGadgetHingeAngleReader _physicsGadgetHingeAngleReader;
        [SerializeField] private KeyUIPresenter _keyUIPresenter;

        private Grabbable _keyGrabbable;
        private Rigidbody _keyRigidbody;

        [SerializeField]
        private int _ignitionAngle;

        [SerializeField]
        private int _minStartEngineAngle;

        [SerializeField]
        private int _maxStartEngineAngle;


        private const float _minCorrectStartEngineTime = 2;

        private bool _isEngineCountdownStarted;

        private Coroutine _startEngineCountdownCoroutine;

        private Coroutine _checkStarting;

        private float _startEngineTime;

        private bool _isKeyGrabbed;

        public event Action OnKeyOnOffPosition;

        public event Action OnKeyInIgnitionPosition;

        public event Action OnStartEngineSuccessfully;

        public event Action OnStartEngineUnsuccessfully;

        public event Action OnStopGrabKeyReleased;

        private KeyState _keyState;
        private KeyState _previosKeyState;
        
        private float _currentKeyAngel;
        private float _previousKeyAngel;

        public bool IsEngineWorking { private set; get; }

        private void Awake()
        {
            _keyGrabbable = _key.GetComponent<Grabbable>();
            _keyRigidbody = _key.GetComponent<Rigidbody>();

            _keyRigidbody.isKinematic = true;
        }

        private void Start()
        {
            _keyGrabbable.OnHighlightEvent += ProcessOnHighlight;
            _keyGrabbable.OnUnhighlightEvent += ProcessOnUnhighlight;
        }

        private void OnEnable()
        {
            _keyGrabbable.OnGrabEvent += OnKeyGrabbed;
            _keyGrabbable.OnReleaseEvent += OnKeyReleased;
            _keyGrabbable.OnHighlightEvent += ProcessOnHighlight;
            _keyGrabbable.OnUnhighlightEvent += ProcessOnUnhighlight;
        }

        private void OnDisable()
        {
            _keyGrabbable.OnReleaseEvent -= OnKeyReleased;
            _keyGrabbable.OnGrabEvent -= OnKeyGrabbed;
            _keyGrabbable.OnHighlightEvent -= ProcessOnHighlight;
            _keyGrabbable.OnUnhighlightEvent -= ProcessOnUnhighlight;
        }

        private async void Update()
        {
            _previousKeyAngel = _currentKeyAngel;
            _currentKeyAngel = _key.transform.eulerAngles.z;

            var value = _physicsGadgetHingeAngleReader.GetValue();

            if (!_isKeyGrabbed) return;

            _keyUIPresenter.SetAngle(value);

            _starter.transform.eulerAngles = _key.transform.eulerAngles;

            if (IsKeyInStartEnginePosition())
            {
                if (_isEngineCountdownStarted) return;

                _isEngineCountdownStarted = true;
                _startEngineCountdownCoroutine = StartCoroutine(StartEngineCountdown());

            }
            else
            {
                StopCountdownEngineCoroutine();
            }

            if (_keyState != KeyState.Ingnition && IsKeyInIgnitionPosition())
            {
                _keyState = KeyState.Ingnition;

                IsEngineWorking = false;
                OnKeyInIgnitionPosition?.Invoke();

                _keyGrabbable.ForceHandsRelease();
                _key.transform.DORotate(_key.transform.eulerAngles.SetCoordinates(z: _ignitionAngle), 0.1f);
            }
        }

        public void SetInteractive(bool isInteractive)
        {
            _keyGrabbable.enabled = isInteractive;
        }

        private void OnKeyReleased(Hand hand, Grabbable grabbable)
        {
            StopCoroutine(_checkStarting);
            _keyUIPresenter.SetActive(false);
            _keyRigidbody.isKinematic = true;
            _isKeyGrabbed = false;

            if (_keyState != KeyState.Off && IsKeyInOffPosition())
            {
                _keyState = KeyState.Off;
                _previosKeyState = KeyState.Off;

                IsEngineWorking = false;
                OnKeyOnOffPosition?.Invoke();
            }

            if (IsKeyInIgnitionPosition())
            {
                _keyState = KeyState.Ingnition;
                _previosKeyState = KeyState.Ingnition;
            }

            if (IsKeyInStartEnginePosition())
            {
                if (_startEngineTime > _minCorrectStartEngineTime)
                {
                    IsEngineWorking = true;
                    OnStartEngineSuccessfully?.Invoke();
                }

                _key.transform.DORotate(new Vector3(_key.transform.eulerAngles.x, _key.transform.eulerAngles.y, _ignitionAngle), 0.1f);
            }

            OnStopGrabKeyReleased?.Invoke();
            StopCountdownEngineCoroutine();
        }

        private bool IsKeyInOffPosition()
        {
            return _key.transform.eulerAngles.z == 0;
        }

        private void StopCountdownEngineCoroutine()
        {
            if (_startEngineCountdownCoroutine != null)
            {
                StopCoroutine(_startEngineCountdownCoroutine);

                _startEngineCountdownCoroutine = null;

                _startEngineTime = 0;

                _isEngineCountdownStarted = false;
            }
        }

        private void OnKeyGrabbed(Hand hand, Grabbable grabbable)
        {
            _checkStarting = StartCoroutine(CheckStarting());
            _keyRigidbody.isKinematic = false;

            _isKeyGrabbed = true;

            _keyUIPresenter.SetActive(true);

            if (IsKeyInOffPosition())
            {
                OnKeyOnOffPosition?.Invoke();
            }

            StopCountdownEngineCoroutine();
        }

        private bool IsKeyInStartEnginePosition()
        {
            return _key.transform.eulerAngles.z > _minStartEngineAngle
                && _key.transform.eulerAngles.z < _maxStartEngineAngle;
        }

        private bool IsKeyInIgnitionPosition()
        {
            return IsReachedTarget(_currentKeyAngel, _previousKeyAngel, _ignitionAngle);
        }
        
        private bool IsReachedTarget(float currentValue, float previousValue, float targetValue)
        {
            return currentValue > previousValue
                ? targetValue > previousValue && targetValue < currentValue
                : targetValue < previousValue && targetValue > currentValue;
        }

        private IEnumerator StartEngineCountdown()
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);

                _startEngineTime++;
            }
        }

        private IEnumerator CheckStarting()
        {
            while (!IsKeyInStartEnginePosition())
            {
                yield return new WaitForSeconds(0.1f);
            }

            _keyState = KeyState.StartEngine;

            OnStartEngineUnsuccessfully?.Invoke();

            while (_startEngineTime < _minCorrectStartEngineTime)
            {
                yield return new WaitForSeconds(0.1f);
            }

            IsEngineWorking = true;
            OnStartEngineSuccessfully?.Invoke();
            
            _keyGrabbable.ForceHandsRelease();
        }

        private void ProcessOnHighlight(Hand hand, Grabbable grabbable)
        {
            _keyUIPresenter.SetActive(true);
        }

        private void ProcessOnUnhighlight(Hand hand, Grabbable grabbable)
        {
            _keyUIPresenter.SetActive(false);
        }
    }

    public enum KeyState
    {
        Off,
        Ingnition,
        StartEngine
    }
}
