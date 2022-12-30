using System;
using System.Threading.Tasks;
using _Project.Scripts.InteractableObjects.Common;
using Autohand;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.ManualTransmission
{
    public class ManualTransmissionHandler : MonoBehaviour
    {
        [SerializeField] private Grabbable _grabbable;
        [SerializeField] private PhysicsGadgetJoystick _physicsGadgetJoystick;
        [SerializeField] private ManualTransmissionUIPresenter _transmissionUIPresenter;
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private SphereCollider _sphereCollider;

        public event Action<ManualTransmissionState> OnStateChange;
        
        private const float MAX_RANGE = 0.85f;
        private const float RESET_TIME = 0.3f;
        private bool _needTrackMovement;
        private Quaternion _fixedRotation;
        private ManualTransmissionPosition _previousManualTransmissionPosition = ManualTransmissionPosition.Neutral;
        private ManualTransmissionPosition _manualTransmissionPosition = ManualTransmissionPosition.Neutral;
        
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

            var restrictedValue = GetRestrictedValue(_physicsGadgetJoystick.GetValue(), MAX_RANGE);
            var trajectory = GetTrajectory(restrictedValue);
            var newManualTransmissionPosition = GetTransmissionPosition(trajectory);
            
            if (newManualTransmissionPosition != ManualTransmissionPosition.Unassigned 
                && newManualTransmissionPosition != _manualTransmissionPosition)
            {
                _previousManualTransmissionPosition = _manualTransmissionPosition;
                _manualTransmissionPosition = newManualTransmissionPosition;
            }
            
            GenerateEvent();
            _transmissionUIPresenter.SetPosition(trajectory);
        }

        private float GetRestrictedValue(float value, float restriction)
        {
            var absValue = Mathf.Abs(value);

            return absValue > restriction ? Mathf.Sign(value) : restriction * value;
        }

        private Vector2 GetRestrictedValue(Vector2 value, float restriction)
        {
            return new Vector2(GetRestrictedValue(value.x, restriction), GetRestrictedValue(value.y, restriction));
        }
        
        private void ProcessOnHighlight(Hand hand, Grabbable grabbable)
        {
            _transmissionUIPresenter.gameObject.SetActive(true);
        }
        
        private void ProcessOnUnhighlight(Hand hand, Grabbable grabbable)
        {
            _transmissionUIPresenter.gameObject.SetActive(false);
        }

        private Vector2 GetTrajectory(Vector2 movement)
        {
            switch (_manualTransmissionPosition)
            {
                case ManualTransmissionPosition.Neutral: 
                    return Mathf.Abs(movement.x) > Mathf.Abs(movement.y) 
                        ? new Vector2(movement.x, GrabableConstans.MIDDLE_MOVING_VALUE) 
                        : new Vector2(GrabableConstans.MIDDLE_MOVING_VALUE, movement.y);
                
                case ManualTransmissionPosition.NeutralLeft:
                    return Mathf.Abs(movement.x + GrabableConstans.MAX_MOVING_VALUE) > Mathf.Abs(movement.y)
                        ? new Vector2(movement.x, GrabableConstans.MIDDLE_MOVING_VALUE)
                        : new Vector2(GrabableConstans.MIN_MOVING_VALUE, movement.y);
                
                case ManualTransmissionPosition.NeutralRight:
                    return Mathf.Abs(movement.x - GrabableConstans.MAX_MOVING_VALUE) > Mathf.Abs(movement.y)
                        ? new Vector2(movement.x, GrabableConstans.MIDDLE_MOVING_VALUE) 
                        : new Vector2(GrabableConstans.MAX_MOVING_VALUE, movement.y);
                
                case ManualTransmissionPosition.Reverse: return new Vector2(GrabableConstans.MIN_MOVING_VALUE, movement.y);
                case ManualTransmissionPosition.First: return new Vector2(GrabableConstans.MIN_MOVING_VALUE, movement.y);
                case ManualTransmissionPosition.Second: return new Vector2(GrabableConstans.MIDDLE_MOVING_VALUE, movement.y);
                case ManualTransmissionPosition.Third: return new Vector2(GrabableConstans.MIDDLE_MOVING_VALUE, movement.y);
                case ManualTransmissionPosition.Fours: return new Vector2(GrabableConstans.MAX_MOVING_VALUE, movement.y);
                case ManualTransmissionPosition.Fives: return new Vector2(GrabableConstans.MAX_MOVING_VALUE, movement.y);
                default:
                    return Mathf.Abs(movement.x) > Mathf.Abs(movement.y) 
                        ? new Vector2(movement.x, GrabableConstans.MIDDLE_MOVING_VALUE)
                        : new Vector2(GrabableConstans.MIDDLE_MOVING_VALUE, movement.y);
            }
        }

        private ManualTransmissionPosition GetTransmissionPosition(Vector2 currentMovement)
        {
            var newManualTransmissionPosition = ManualTransmissionPosition.Unassigned;

            if (Mathf.Abs(Vector2.Distance(currentMovement, new Vector2(GrabableConstans.MIDDLE_MOVING_VALUE, GrabableConstans.MIDDLE_MOVING_VALUE))) < GrabableConstans.ACCURACY)
                newManualTransmissionPosition = ManualTransmissionPosition.Neutral;

            if (Mathf.Abs(Vector2.Distance(currentMovement,new Vector2(GrabableConstans.MIN_MOVING_VALUE, GrabableConstans.MIDDLE_MOVING_VALUE))) < GrabableConstans.ACCURACY)
                newManualTransmissionPosition = ManualTransmissionPosition.NeutralLeft;
            
            if (Mathf.Abs(Vector2.Distance(currentMovement, new Vector2(GrabableConstans.MAX_MOVING_VALUE, GrabableConstans.MIDDLE_MOVING_VALUE))) < GrabableConstans.ACCURACY)
                newManualTransmissionPosition = ManualTransmissionPosition.NeutralRight;
            
            if (Mathf.Abs(Vector2.Distance(currentMovement, new Vector2(GrabableConstans.MIN_MOVING_VALUE, GrabableConstans.MAX_MOVING_VALUE))) < GrabableConstans.ACCURACY)
                newManualTransmissionPosition = ManualTransmissionPosition.Reverse;
            
            if (Mathf.Abs(Vector2.Distance(currentMovement, new Vector2(GrabableConstans.MIN_MOVING_VALUE, GrabableConstans.MIN_MOVING_VALUE))) < GrabableConstans.ACCURACY)
                newManualTransmissionPosition = ManualTransmissionPosition.First;
            
            if (Mathf.Abs(Vector2.Distance(currentMovement, new Vector2(GrabableConstans.MIDDLE_MOVING_VALUE, GrabableConstans.MAX_MOVING_VALUE))) < GrabableConstans.ACCURACY)
                newManualTransmissionPosition = ManualTransmissionPosition.Second;
            
            if (Mathf.Abs(Vector2.Distance(currentMovement, new Vector2(GrabableConstans.MIDDLE_MOVING_VALUE, GrabableConstans.MIN_MOVING_VALUE))) < GrabableConstans.ACCURACY)
                newManualTransmissionPosition = ManualTransmissionPosition.Third;
            
            if (Mathf.Abs(Vector2.Distance(currentMovement, new Vector2(GrabableConstans.MAX_MOVING_VALUE, GrabableConstans.MAX_MOVING_VALUE))) < GrabableConstans.ACCURACY)
                newManualTransmissionPosition = ManualTransmissionPosition.Fours;
            
            if (Mathf.Abs(Vector2.Distance(currentMovement, new Vector2(GrabableConstans.MAX_MOVING_VALUE, GrabableConstans.MIN_MOVING_VALUE))) < GrabableConstans.ACCURACY)
                newManualTransmissionPosition = ManualTransmissionPosition.Fives;

            return newManualTransmissionPosition;
        }

        private void GenerateEvent()
        {
            if (_manualTransmissionPosition != _previousManualTransmissionPosition
                && _manualTransmissionPosition != ManualTransmissionPosition.NeutralLeft
                && _manualTransmissionPosition != ManualTransmissionPosition.NeutralRight)
            {
                OnStateChange?.Invoke((ManualTransmissionState) Enum.Parse(typeof(ManualTransmissionState), _manualTransmissionPosition.ToString()));
            }
        }

        private void ProcessOnGrab(Hand hand, Grabbable grabbable)
        {
            _needTrackMovement = true;
            _rigidbody.freezeRotation = false;
            _transmissionUIPresenter.gameObject.SetActive(true);
        }
        
        private async void ProcessOnRelease(Hand hand, Grabbable grabbable)
        {
            var restrictedValue = GetRestrictedValue(_physicsGadgetJoystick.GetValue(), MAX_RANGE);
            var trajectory = GetTrajectory(restrictedValue);
            var newManualTransmissionPosition = GetTransmissionPosition(trajectory);
            
            if (newManualTransmissionPosition == ManualTransmissionPosition.Unassigned 
                || newManualTransmissionPosition == ManualTransmissionPosition.NeutralLeft
                || newManualTransmissionPosition == ManualTransmissionPosition.NeutralRight)
            {
                await Task.Delay(TimeSpan.FromSeconds(RESET_TIME));
                _previousManualTransmissionPosition = ManualTransmissionPosition.Neutral;
                _manualTransmissionPosition = ManualTransmissionPosition.Neutral;
            }
            
            _needTrackMovement = false;
            _rigidbody.freezeRotation = true;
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