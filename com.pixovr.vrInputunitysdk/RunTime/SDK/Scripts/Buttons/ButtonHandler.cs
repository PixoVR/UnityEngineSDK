using System;
using Autohand;
using UnityEngine;

namespace PixoVR.Vrinput.VrInput_Unity_Sdk.RunTime.SDK.Scripts.Buttons
{
    public class ButtonHandler : MonoBehaviour
    {
        [SerializeField] private Grabbable _grabbable;
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private ConfigurableJoint _joint;
        [SerializeField] private LineMoverInput _lineMoverInput;
        [SerializeField] private ButtonUIPresenter _buttonUIPresenter;
        [SerializeField] private float _pressingThreshold = 0.0f;
        
        
        public event Action<bool> OnPressed;
        public event Action OnInteracted;

        private bool _needTrackMovement;
        private bool isPressed;

        private void Awake()
        {
            _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            _grabbable.OnGrabEvent += ProcessOnGrab;
            _grabbable.OnReleaseEvent += ProcessOnRelease;
            _grabbable.OnHighlightEvent += ProcessOnHighlight;
            _grabbable.OnUnhighlightEvent += ProcessOnUnhighlight;
        }
        
        protected void Start()
        {
            _joint.autoConfigureConnectedAnchor = false;
            _joint.connectedAnchor = transform.localPosition + transform.forward.normalized * (_joint.linearLimit.limit / 2);
        }
        
        private void Update()
        {
            if(!_needTrackMovement) return;

            var value = _lineMoverInput.GetValue();

            if (isPressed && value > _pressingThreshold)
            {
                isPressed = false;
                _buttonUIPresenter.SetState(false);
                OnPressed?.Invoke(false);
            }
            
            if (!isPressed && value < _pressingThreshold)
            {
                isPressed = true;
                _buttonUIPresenter.SetState(true);
                OnPressed?.Invoke(true);
            }
        }
        
        private void ProcessOnHighlight(Hand hand, Grabbable grabbable)
        {
            OnInteracted?.Invoke();
            _buttonUIPresenter.gameObject.SetActive(true);
        }
        
        private void ProcessOnUnhighlight(Hand hand, Grabbable grabbable)
        {
            _buttonUIPresenter.gameObject.SetActive(false);
        }
        
        private void ProcessOnGrab(Hand hand, Grabbable grabbable)
        {
            _needTrackMovement = true;
            _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
            _buttonUIPresenter.gameObject.SetActive(true);
        }
        
        private void ProcessOnRelease(Hand hand, Grabbable grabbable)
        {
            _needTrackMovement = false;
            _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            _buttonUIPresenter.gameObject.SetActive(false);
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