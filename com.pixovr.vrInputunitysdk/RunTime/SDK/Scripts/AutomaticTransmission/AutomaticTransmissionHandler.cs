using System;
using System.Threading.Tasks;
using _Project.Scripts.InteractableObjects.Common;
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
        
        private const float RESET_TIME = 0.3f;
        
        private bool _needTrackMovement;
        private Quaternion _fixedRotation;
        private AutomaticTransmissionState _transmissionPosition = AutomaticTransmissionState.Neutral;
        
        public void SetInteractionStatus(bool state)
        {
            _sphereCollider.enabled = state;
        }
        
        private void Awake()
        {
            _rigidbody.freezeRotation = true;
            _grabbable.OnGrabEvent += ProcessOnGrab;
            _grabbable.OnReleaseEvent += ProcessOnRelease;

            _grabbable.OnHighlightEvent += ProcessOnHighlight;
            _grabbable.OnUnhighlightEvent += ProcessOnUnhighlight;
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
            if (Mathf.Abs(currentMovement) < GrabableConstans.ACCURACY)
                return AutomaticTransmissionState.Neutral;

            if (currentMovement > GrabableConstans.MIDDLE_MOVING_VALUE)
            {
                if (Mathf.Abs(GrabableConstans.MAX_MOVING_VALUE - currentMovement) < GrabableConstans.ACCURACY)
                    return AutomaticTransmissionState.Reverse;
            }
            else
            {
                if (Mathf.Abs(GrabableConstans.MAX_MOVING_VALUE + currentMovement) < GrabableConstans.ACCURACY)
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
                await Task.Delay(TimeSpan.FromSeconds(RESET_TIME));
                _transmissionPosition = AutomaticTransmissionState.Neutral;
            }
            
            _needTrackMovement = false;
            _rigidbody.freezeRotation = true;
            _transmissionUIPresenter.gameObject.SetActive(false);
        }

        private void ProcessOnHighlight(Hand hand, Grabbable grabbable)
        {
            _transmissionUIPresenter.gameObject.SetActive(true);
        }
        
        private void ProcessOnUnhighlight(Hand hand, Grabbable grabbable)
        {
            _transmissionUIPresenter.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            _grabbable.OnGrabEvent += ProcessOnGrab;
            _grabbable.OnReleaseEvent += ProcessOnRelease;
            _grabbable.OnHighlightEvent += ProcessOnHighlight;
            _grabbable.OnUnhighlightEvent += ProcessOnUnhighlight;
        }
        
        private void OnDisable()
        {
            _grabbable.OnGrabEvent -= ProcessOnGrab;
            _grabbable.OnReleaseEvent -= ProcessOnRelease;
            _grabbable.OnHighlightEvent -= ProcessOnHighlight;
            _grabbable.OnUnhighlightEvent -= ProcessOnUnhighlight;
        }
        
        private void OnDestroy()
        {
            _grabbable.OnGrabEvent -= ProcessOnGrab;
            _grabbable.OnReleaseEvent -= ProcessOnRelease;
            _grabbable.OnHighlightEvent -= ProcessOnHighlight;
            _grabbable.OnUnhighlightEvent -= ProcessOnUnhighlight;
        }
    }
}