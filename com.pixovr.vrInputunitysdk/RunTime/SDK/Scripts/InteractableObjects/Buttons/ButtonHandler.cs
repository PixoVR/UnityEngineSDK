using System;
using Autohand;
using PixoVR.Vrinput;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Buttons
{
    public class ButtonHandler : MonoBehaviour
    {
        [SerializeField] private Grabbable _grabbable;
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private ConfigurableJoint _joint;
        [SerializeField] private LineJointHandler _lineJointHandler;
        [SerializeField] private ButtonUIPresenter _buttonUIPresenter;
        [SerializeField] private float _pressingThreshold = -0.5f;
        [SerializeField] private MeshRenderer _meshRenderer;
        
        [ColorUsage(false, true)]
        [SerializeField] private Color _outStateEmission;
        
        [ColorUsage(false, true)] 
        [SerializeField] private Color _inStateEmission;

        private const string EMISSION_COLOR_NAME = "_EmissionColor";
        
        public bool IsPressed { get; private set; }
        public bool IsInteractive { get; private set; }
        public event Action<bool> OnPressed;
        public event Action OnRelease;
        public event Action OnInteracted;

        private bool _needTrackMovement;

        private void Awake()
        {
            _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            _joint.connectedAnchor = _rigidbody.position + transform.forward.normalized * (_joint.linearLimit.limit);
            SetMaterialEmission(false);
            
            _grabbable.OnGrabEvent += ProcessOnGrab;
            _grabbable.OnReleaseEvent += ProcessOnRelease;
            _grabbable.OnHighlightEvent += ProcessOnHighlight;
            _grabbable.OnUnhighlightEvent += ProcessOnUnhighlight;
        }

        public void SetInteractive(bool isInteractive)
        {
            _grabbable.enabled = isInteractive;
            IsInteractive = isInteractive;
        }

        public void SetPressed(bool isPressed)
        {
            if(IsPressed == isPressed) return;
            
            _rigidbody.transform.position = isPressed
                ? _joint.connectedAnchor + _rigidbody.transform.forward.normalized * _joint.linearLimit.limit
                : _joint.connectedAnchor - _rigidbody.transform.forward.normalized * _joint.linearLimit.limit;

            PressedButton(isPressed);
        }

        private void Update()
        {
            if(!_needTrackMovement) return;

            var value = _lineJointHandler.GetValue();
            
            if (IsPressed && value > _pressingThreshold)
            {
                PressedButton(false);
            }
            
            if (!IsPressed && value < _pressingThreshold)
            {
                PressedButton(true);
            }
        }

        private void SetMaterialEmission(bool isPressed)
        {
            var color = isPressed ? _inStateEmission : _outStateEmission;
            _meshRenderer.material.SetColor(EMISSION_COLOR_NAME, color);
        }

        private void PressedButton(bool isPressed)
        {
            IsPressed = isPressed;
            SetMaterialEmission(isPressed);
            _buttonUIPresenter.SetState(isPressed);
            OnPressed?.Invoke(isPressed);
        }

        private void ProcessOnHighlight(Hand hand, Grabbable grabbable)
        {
            _buttonUIPresenter.SetActive(true);
        }
        
        private void ProcessOnUnhighlight(Hand hand, Grabbable grabbable)
        {
            _buttonUIPresenter.SetActive(false);
        }
        
        private void ProcessOnGrab(Hand hand, Grabbable grabbable)
        {
            OnInteracted?.Invoke();
            _needTrackMovement = true;
            _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
            _buttonUIPresenter.SetActive(true);
        }
        
        private void ProcessOnRelease(Hand hand, Grabbable grabbable)
        {
            _needTrackMovement = false;
            _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
            _buttonUIPresenter.SetActive(false);
            OnRelease?.Invoke();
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