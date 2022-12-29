using System;
using System.Threading.Tasks;
using _Project.Scripts.InteractableObjects.ManualTransmission;
using Autohand;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.AutomaticTransmission
{
    public class AutomaticTransmissionHandler : MonoBehaviour
    {
        [SerializeField] private Grabbable _grabbable;
        [SerializeField] private PhysicsGadgetHingeAngleReader _physicsGadgetHingeAngleReader;
        [SerializeField] private AutomaticTransmissionUIPresenter _transmissionUIPresenter;
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private SphereCollider _sphereCollider;

        public event Action<AutomaticTransmissionState> OnStateChange;
        
        private bool _needTrackMovement;
        private Quaternion _fixedRotation;
        private AutomaticTransmissionState _transmissionPosition = AutomaticTransmissionState.Neutral;
        
        private void Awake()
        {
            _rigidbody.freezeRotation = true;
            _grabbable.OnGrabEvent += ProcessOnGrab;
            _grabbable.OnReleaseEvent += ProcessOnRelease;
            _grabbable.OnHighlightEvent += (hand, grabbable) =>
            {
                _transmissionUIPresenter.gameObject.SetActive(true);
            };
            
            _grabbable.OnUnhighlightEvent += (hand, grabbable) =>
            {
                _transmissionUIPresenter.gameObject.SetActive(false);
            };
        }

        private void Update()
        {
            if(!_needTrackMovement) return;

            var movingValue = _physicsGadgetHingeAngleReader.GetValue();
            var newManualTransmissionPosition = GetTransmissionState(movingValue);
            
            if (newManualTransmissionPosition.HasValue 
                && newManualTransmissionPosition.Value != _transmissionPosition)
            {
                _transmissionPosition = newManualTransmissionPosition.Value;
                OnStateChange?.Invoke(_transmissionPosition);
            }
            
            _transmissionUIPresenter.SetPosition(movingValue);
        }


        public AutomaticTransmissionState? GetTransmissionState(float currentMovement)
        {
            if (Mathf.Abs(currentMovement) < 0.01f)
                return AutomaticTransmissionState.Neutral;

            if (currentMovement > 0)
            {
                if (Mathf.Abs(1 - currentMovement) < 0.01)
                    return AutomaticTransmissionState.Reverse;
            }
            else
            {
                if (Mathf.Abs(1 + currentMovement) < 0.01)
                    return AutomaticTransmissionState.Drive;        
            }

            return null;
        }


        private void ProcessOnGrab(Hand hand, Grabbable grabbable)
        {
            _needTrackMovement = true;
            _rigidbody.freezeRotation = false;
            _transmissionUIPresenter.gameObject.SetActive(true);
        }
        
        private async void ProcessOnRelease(Hand hand, Grabbable grabbable)
        {
            var movingValue = _physicsGadgetHingeAngleReader.GetValue();
            var newManualTransmissionPosition = GetTransmissionState(movingValue);
            
            if (!newManualTransmissionPosition.HasValue)
            {
                await Task.Delay(TimeSpan.FromSeconds(0.5));
                _transmissionPosition = AutomaticTransmissionState.Neutral;
            }
            
            _needTrackMovement = false;
            _rigidbody.freezeRotation = true;
            _transmissionUIPresenter.gameObject.SetActive(false);
        }

        public void SetInteractionStatus(bool state)
        {
            _sphereCollider.enabled = state;
        }

        private void OnEnable()
        {
            _grabbable.OnGrabEvent += ProcessOnGrab;
            _grabbable.OnReleaseEvent += ProcessOnRelease;
        }
        
        private void OnDisable()
        {
            _grabbable.OnGrabEvent -= ProcessOnGrab;
            _grabbable.OnReleaseEvent -= ProcessOnRelease;
        }
        
        private void OnDestroy()
        {
            _grabbable.OnGrabEvent -= ProcessOnGrab;
            _grabbable.OnReleaseEvent -= ProcessOnRelease;
        }
    }
}