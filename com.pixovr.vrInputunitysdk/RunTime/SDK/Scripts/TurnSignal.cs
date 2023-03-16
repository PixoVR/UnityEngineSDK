using Autohand;
using DG.Tweening;
using System;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TurnSignal : MonoBehaviour
    {
        private Grabbable _grabbable;

        private ConfigurableJoint _configurableJoint;

        private Rigidbody _rigidbody;

        public event Action HandleOnForward;

        public event Action HandleOnBack;

        public event Action HandleOnUp;

        public event Action HandleOnDown;
        public event Action HandleOnDefault;

        private Vector3 _lastJointAngles;

        private bool _isGrabbed;

        private Vector3 _defaultRotation;

        [SerializeField]
        private float _startingPositionRangeAngle = 5;

        private float _startingMinAngleX;

        private float _startingMaxAngleX;

        private float _startingMinAngleY;

        private float _startingMaxAngleY;


        private void Awake()
        {
            _grabbable = GetComponent<Grabbable>();
            _configurableJoint = GetComponent<ConfigurableJoint>();
            _rigidbody = GetComponent<Rigidbody>();

            _rigidbody.isKinematic = true;

            _defaultRotation = new Vector2(GetLimitedEulerXAngle(), GetLimitedEulerYAngle());

            _startingMinAngleX = _defaultRotation.x - _startingPositionRangeAngle;
            _startingMaxAngleX = _defaultRotation.x + _startingPositionRangeAngle;

            _startingMinAngleY = _defaultRotation.y - _startingPositionRangeAngle;
            _startingMaxAngleY = _defaultRotation.y + _startingPositionRangeAngle;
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

        private void Update()
        {
            if (!_isGrabbed) return;

            var limitedEulerAngles = new Vector2(GetLimitedEulerXAngle(), GetLimitedEulerYAngle());

            var absoluteX = Mathf.Abs(limitedEulerAngles.x - _defaultRotation.x);
            var signedY = limitedEulerAngles.y - _defaultRotation.y;
            var absoluteY = Mathf.Abs(signedY);

            if (absoluteX < _startingPositionRangeAngle && absoluteY < _startingPositionRangeAngle)
            {
                _configurableJoint.angularXMotion = ConfigurableJointMotion.Limited;
                _configurableJoint.angularYMotion = ConfigurableJointMotion.Limited;

                return;
            }

            if (absoluteX > absoluteY && _configurableJoint.angularYMotion == ConfigurableJointMotion.Limited)
            {
                _configurableJoint.angularYMotion = ConfigurableJointMotion.Locked;

                return;
            }

            if (absoluteY > absoluteX && _configurableJoint.angularXMotion == ConfigurableJointMotion.Limited)
            {
                if (signedY <= 0)
                {
                    Vector3 fixedAngles = new Vector3(transform.eulerAngles.x, _defaultRotation.y,
                        transform.eulerAngles.z);
                    transform.eulerAngles = fixedAngles;
                    _configurableJoint.angularYMotion = ConfigurableJointMotion.Locked;
                }
                else
                {
                    _configurableJoint.angularXMotion = ConfigurableJointMotion.Locked;
                }

                return;
            }
        }

        private void OnGrabbed(Hand hand, Grabbable grabbable)
        {
            _isGrabbed = true;

            _rigidbody.isKinematic = false;
        }

        private void OnReleased(Hand hand, Grabbable grabbable)
        {
            _isGrabbed = false;

            _rigidbody.velocity = Vector3.zero;
            _rigidbody.isKinematic = true;

            var limitedEulerAngles = new Vector2(GetLimitedEulerXAngle(),GetLimitedEulerYAngle());

            if (limitedEulerAngles.x > _startingMinAngleX && limitedEulerAngles.x < _startingMaxAngleX && limitedEulerAngles.y > _startingMinAngleY
                && limitedEulerAngles.y < _startingMaxAngleY)
            {
                transform.DORotate(new Vector3(_defaultRotation.x, _defaultRotation.y), 0.3f);
                HandleOnDefault?.Invoke();
                return;

            }

            if (limitedEulerAngles.x < _startingMinAngleX)
            {
                transform.DORotate(new Vector3(_defaultRotation.x + _configurableJoint.lowAngularXLimit.limit, _defaultRotation.y, 0), 0.3f);

                HandleOnDown?.Invoke();

                return;
            }

            if (limitedEulerAngles.x > _startingMaxAngleX)
            {
                transform.DORotate(new Vector3(_defaultRotation.x + _configurableJoint.highAngularXLimit.limit, _defaultRotation.y, 0), 0.3f);

                HandleOnUp?.Invoke();

                return;
            }

            if (limitedEulerAngles.y < _startingMinAngleY)
            {
                transform.DORotate(new Vector3(_defaultRotation.x, _defaultRotation.y - _configurableJoint.angularYLimit.limit, 0), 0.3f);

                HandleOnBack?.Invoke();

                return;
            }

            if (limitedEulerAngles.y > _startingMaxAngleY)
            {
                transform.DORotate(new Vector3(_defaultRotation.x, _defaultRotation.y + _configurableJoint.angularYLimit.limit, 0), 0.3f);

                HandleOnForward?.Invoke();

                return;
            }
        }

        private float GetLimitedEulerYAngle()
        {
            if (transform.eulerAngles.y > 180)
            {
                return transform.eulerAngles.y - 360;
            }
            else
            {
                return transform.eulerAngles.y;
            }
        }

        private float GetLimitedEulerXAngle()
        {
            if (transform.eulerAngles.x > 180)
            {
                return transform.eulerAngles.x - 360;
            }
            else
            {
                return transform.eulerAngles.x
                    ;
            }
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