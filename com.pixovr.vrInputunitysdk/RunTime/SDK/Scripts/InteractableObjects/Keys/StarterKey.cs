using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using System;
using System.Collections;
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

        private float _minIgnitionPosition = 40;

        private float _maxIgnitionPosition = 50;

        private float _startEnginePosition = 90;

        private const float _minCorrectStartEngineTime = 2;

        private bool _isEngineCountdownStarted;

        private Coroutine _startEngineCountdownCoroutine;
        
        private Coroutine _checkStarting;

        private float _startEngineTime;

        private bool _isKeyGrabbed;

        private AudioService _audioService;

        public event Action OnKeyOnOffPosition;

        public event Action OnKeyInIgnitionPosition;
        
        public event Action OnStartEngineSuccessfully;
        
        public event Action OnStartEngineUnsuccessfully;
        
        public event Action OnStopGrabKeyReleased;

        public event Action<StartEngineType> OnKeyOnStartEnginePosition;

        public bool engineWorking = false;

        private void Awake()
        {
            _keyGrabbable = _key.GetComponent<Grabbable>();
            _keyRigidbody = _key.GetComponent<Rigidbody>();

            _keyRigidbody.isKinematic = true;
        }

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();

            _keyUIPresenter.SetActive(false);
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

        private void Update()
        {
            if (!_isKeyGrabbed) return;

            var value = _physicsGadgetHingeAngleReader.GetValue();
            _keyUIPresenter.SetAngel(value);
            
            _starter.transform.eulerAngles = _key.transform.eulerAngles;

            if (IsKeyInStartEnginePosition())
            {
                // if (_startEngineTime < _minCorrectStartEngineTime)
                // {
                //     OnStartEngineUnsuccessfully?.Invoke();
                //     OnKeyOnStartEnginePosition?.Invoke(StartEngineType.Unsuccessfully);
                //
                //     Debug.Log("Update StartEngineType.Unsuccessfully");
                // }
                if (_isEngineCountdownStarted) return;

                _isEngineCountdownStarted = true;
                _startEngineCountdownCoroutine = StartCoroutine(StartEngineCountdown());
                
            }
            else
            {
                StopCountdownEngineCoroutine();
                // if (IsKeyInIgnitionPosition())
                // {
                //     OnKeyInIgnitionPosition?.Invoke();
                //     Debug.Log("OnIgnition");
                // }
            }
        }

        private void OnKeyReleased(Hand hand, Grabbable grabbable)
        {
            StopCoroutine(_checkStarting);
            _keyUIPresenter.SetActive(false);
            _keyRigidbody.isKinematic = true;
            _isKeyGrabbed = false;

            if (IsKeyInOffPosition())
            {
                engineWorking = false;
                OnKeyOnOffPosition();
            }

            if (IsKeyInIgnitionPosition())
            {
                engineWorking = false;
                OnKeyInIgnitionPosition?.Invoke();
                Debug.Log("OnIgnition");
            }
            

            // if (IsKeyInStartEnginePosition())
            // {
            //     var angle = _key.transform.eulerAngles.z;
            //     angle = (_maxIgnitionPosition +_minIgnitionPosition)/2;
            // }
            if (IsKeyInStartEnginePosition())
            {
                if (_startEngineTime > _minCorrectStartEngineTime)
                {
                    engineWorking = true;
                    OnStartEngineSuccessfully?.Invoke();
                    OnKeyOnStartEnginePosition?.Invoke(StartEngineType.Successfully);
                    Debug.Log("StartEngineType.Successfully");
                }
                
                _key.transform.DORotate(new Vector3(_key.transform.eulerAngles.x, _key.transform.eulerAngles.y, _minIgnitionPosition+5f),0.1f);
                // else
                // {
                //     OnKeyOnStartEnginePosition?.Invoke(StartEngineType.Unsuccessfully);
                //     Debug.Log("StartEngineType.Unsuccessfully");
                // }
            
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

            // _audioService.PlayFX("grab");
            
            // _keyPositionPanel.gameObject.SetActive(false);

            // _keyRigidbody.isKinematic = true;

            // _isKeyGrabbed = false;

            if (IsKeyInOffPosition())
            {
                OnKeyOnOffPosition();
            }

            if (IsKeyInIgnitionPosition())
            {
                OnKeyInIgnitionPosition?.Invoke();

                Debug.Log(" OnKeyGrabbed OnIgnition");
            }

            // if (IsKeyInStartEnginePosition())
            // {
            //     // if (_startEngineTime > _minCorrectStartEngineTime)
            //     // {
            //     //     OnStartEngineSuccessfully?.Invoke();
            //     //     OnKeyOnStartEnginePosition?.Invoke(StartEngineType.Successfully);
            //     //
            //     //     Debug.Log("StartEngineType.Successfully");
            //     // }
            //     if (_startEngineTime < _minCorrectStartEngineTime)
            //     // else
            //     {
            //         OnStartEngineUnsuccessfully?.Invoke();
            //         OnKeyOnStartEnginePosition?.Invoke(StartEngineType.Unsuccessfully);
            //
            //         Debug.Log("StartEngineType.Unsuccessfully");
            //     }
            // }

            StopCountdownEngineCoroutine();
        }

        private bool IsKeyInStartEnginePosition()
        {
            return _key.transform.eulerAngles.z >= _startEnginePosition - 1;
        }

        private bool IsKeyInIgnitionPosition()
        {
            return _key.transform.eulerAngles.z > _minIgnitionPosition
                        && _key.transform.eulerAngles.z < _maxIgnitionPosition;
        }

        private IEnumerator StartEngineCountdown()
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);

                _startEngineTime++;

                Debug.Log("StartEngineCountdown. Time  " + _startEngineTime);
            }
        }
        
        private IEnumerator CheckStarting()
        {
            while (!IsKeyInIgnitionPosition())
            {
                yield return new WaitForSeconds(0.1f);
            }
            
            OnKeyInIgnitionPosition?.Invoke();
            
            while (!IsKeyInStartEnginePosition())
            {
                yield return new WaitForSeconds(0.1f);
                
            }
            
            Debug.Log("CheckStarting StartEngineType.Unsuccessfully");
            OnStartEngineUnsuccessfully?.Invoke();
            OnKeyOnStartEnginePosition?.Invoke(StartEngineType.Unsuccessfully);
            
            while(_startEngineTime < _minCorrectStartEngineTime)
            {
                yield return new WaitForSeconds(0.1f);
            }

            Debug.Log("CheckStarting StartEngineType.Successfully");
            engineWorking = true;
            OnStartEngineSuccessfully?.Invoke();
            OnKeyOnStartEnginePosition?.Invoke(StartEngineType.Successfully);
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

    public enum StartEngineType
    {
        Successfully,
        Unsuccessfully
    }
}
