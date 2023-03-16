using Autohand;
using System.Collections;
using UnityEngine;

namespace JJKeller.LobbySdk
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Grabbable))]
    public class DemoObject : MonoBehaviour
    {
        private Grabbable _grabbable;

        private Rigidbody _grabbableRigidbody;

        private Vector3 _defaultPosition;
        
        private Vector3 _defaultRotation;

        private Coroutine _respawnCoroutine;

        private const float RESPAWN_DELAY = 3;

        private void Awake()
        {
            _grabbable = GetComponent<Grabbable>();
            _grabbableRigidbody = GetComponent<Rigidbody>();

            _defaultPosition = transform.position;
            _defaultRotation = transform.eulerAngles;

            _grabbableRigidbody.isKinematic = true;
        }

        private void OnEnable()
        {
            _grabbable.OnGrabEvent += OnObjectGrabbed;
            _grabbable.OnReleaseEvent += OnObjectReleased;
        }

        private void OnDisable()
        {
            _grabbable.OnGrabEvent -= OnObjectGrabbed;
            _grabbable.OnReleaseEvent -= OnObjectReleased;
        }

        private void OnObjectGrabbed(Hand hand, Grabbable grabbable)
        {
            if (_respawnCoroutine != null)
            {
                StopCoroutine(_respawnCoroutine);
            }

            _grabbableRigidbody.isKinematic = false;
        }

        private void OnObjectReleased(Hand hand, Grabbable grabbable)
        {
            _respawnCoroutine = StartCoroutine(RespawnCoroutine());
        }

        private IEnumerator RespawnCoroutine()
        {
            yield return new WaitForSeconds(RESPAWN_DELAY);

            transform.position = _defaultPosition;
            transform.eulerAngles = _defaultRotation;

            _respawnCoroutine = null;

            _grabbableRigidbody.isKinematic = true;
        }
    }
}
