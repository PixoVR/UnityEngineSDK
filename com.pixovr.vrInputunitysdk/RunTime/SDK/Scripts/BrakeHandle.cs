using Autohand;
using System;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class BrakeHandle : MonoBehaviour
    {
        private HingeJoint _hinjeJoint;
        private Rigidbody _rigidbody;
        private Grabbable _grabbable;
        private float threadhold = 0.2f;

        public event Action HandleOnDown;
        public event Action HandleOnUp;

        private Vector3 _defaultRotation;

        private void Awake()
        {
            _hinjeJoint = GetComponent<HingeJoint>();
            _rigidbody = GetComponent<Rigidbody>();
            _grabbable = GetComponent<Grabbable>();

            _rigidbody.isKinematic = true;

            _defaultRotation = transform.eulerAngles;
        }

        private void OnEnable()
        {
            _grabbable.OnGrabEvent += OnGrabbed;
            _grabbable.OnReleaseEvent += OnReleased;
        }

        private void OnDisable()
        {
            _grabbable.OnGrabEvent -= OnGrabbed;
            _grabbable.OnReleaseEvent -= OnReleased;
        }

        private void OnGrabbed(Hand hand, Grabbable grabbable)
        {
            SetInteractive(true);
        }

        private void OnReleased(Hand hand, Grabbable grabbable)
        {
            if (_hinjeJoint.angle - threadhold <= _hinjeJoint.limits.min)
            {
                _rigidbody.isKinematic = true;

                HandleOnDown?.Invoke();
            }
            else
            {
                _rigidbody.isKinematic = true;
                HandleOnUp?.Invoke();
            }
            
            SetInteractive(false);
        }
        
        public void SetInteractive(bool isInteractive)
        {
            _rigidbody.isKinematic = !isInteractive;
        }

        public void ResetRotation()
        {
            transform.eulerAngles = _defaultRotation;
        }
    }
}