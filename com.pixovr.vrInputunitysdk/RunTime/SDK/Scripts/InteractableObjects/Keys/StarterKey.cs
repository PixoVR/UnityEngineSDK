using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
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
        private int _minIgnitionAngle;

        [SerializeField]
        private int _maxIgnitionAngle;

        [SerializeField]
        private int _minStartEngineAngle;

        [SerializeField]
        private int _maxStartEngineAngle;
        
        [SerializeField]
        private GameObject _dashBoardCheck;
        
        [SerializeField]
        private List<GameObject> _dashBoardEngineONIcons;
        

        private const float _minCorrectStartEngineTime = 2;

        private bool _isEngineCountdownStarted;

        private Coroutine _startEngineCountdownCoroutine;

        private Coroutine _checkStarting;
        
        private Coroutine _checkingDashBoard;

        private float _startEngineTime;

        private bool _isKeyGrabbed;

        public event Action OnKeyOnOffPosition;

        public event Action OnKeyInIgnitionPosition;

        public event Action OnStartEngineSuccessfully;

        public event Action OnStartEngineUnsuccessfully;

        public event Action OnStopGrabKeyReleased;

        private KeyState _keyState;
        private KeyState _previosKeyState;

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
            
            foreach (var icon in _dashBoardEngineONIcons)
            {
                icon.SetActive(true);
            }
            _dashBoardCheck.SetActive(false);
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
            if (_checkingDashBoard != null)
            {
                StopCoroutine(_checkingDashBoard);
            }
            
            _keyGrabbable.OnReleaseEvent -= OnKeyReleased;
            _keyGrabbable.OnGrabEvent -= OnKeyGrabbed;
            _keyGrabbable.OnHighlightEvent -= ProcessOnHighlight;
            _keyGrabbable.OnUnhighlightEvent -= ProcessOnUnhighlight;
        }

        private void Update()
        {
            if (!_isKeyGrabbed) return;

            var value = _physicsGadgetHingeAngleReader.GetValue();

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
                foreach (var icon in _dashBoardEngineONIcons)
                {
                    icon.SetActive(true);
                }

                if (_previosKeyState != KeyState.Ingnition)
                {
                    _checkingDashBoard = StartCoroutine(DashBoardStart());
                }
                
                _keyGrabbable.ForceHandsRelease();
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
                
                foreach (var icon in _dashBoardEngineONIcons)
                {
                    icon.SetActive(false);
                }
                _dashBoardCheck.SetActive(false);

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

                _key.transform.DORotate(new Vector3(_key.transform.eulerAngles.x, _key.transform.eulerAngles.y, _maxIgnitionAngle), 0.1f);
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
            return _key.transform.eulerAngles.z > _minIgnitionAngle
                        && _key.transform.eulerAngles.z < _maxIgnitionAngle;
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
        
        private IEnumerator DashBoardStart()
        {
            _dashBoardCheck.SetActive(true);
            yield return new WaitForSeconds(2f);
            _dashBoardCheck.SetActive(false);
            foreach (var icon in _dashBoardEngineONIcons)
            {
                icon.SetActive(true);
            }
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
