using System.Collections.Generic;
using UnityEngine;

namespace Scripts.UI.UIPositioningSystem
{
    public class VisibilityControlPoint : MonoBehaviour
    {
        private Camera _camera;
        private Transform _cameraTransform;

        private readonly List<ControlPointSignal> _controlPointSignals = new();

        private bool _isActive = false;

        public void Start()
        {
            _camera = CameraSource.Camera;
            _cameraTransform = CameraSource.Camera.transform;
        }

        public void Update()
        {
            if(!_isActive) return;
            
            var movableUIElement = PingInCameraView();
            
            if (movableUIElement != null)
            {
                var controlPointSignal = new ControlPointSignal(transform); 
                _controlPointSignals.Add(controlPointSignal);
                movableUIElement.ProcessIntersection(controlPointSignal);
            }
        }
        
        public void SetActive(bool isActive)
        {
            _isActive = isActive;

            if (!isActive)
            {
                _controlPointSignals.ForEach(x => x.InvokeOnDeactivate());
                _controlPointSignals.Clear();
            }
        }
        
        private IMovableUIElement PingInCameraView()
        {
            Vector3 viewport = _camera.WorldToViewportPoint(transform.position);
            bool inCameraFrustum = IsInRange01(viewport.x) && IsInRange01(viewport.y);
            bool inFrontOfCamera = viewport.z > 0;

            if (inCameraFrustum && inFrontOfCamera)
            {
                RaycastHit hitInfo;
                bool objectBlockingPoint = false;
 
                Vector3 directionBetween = transform.position - _cameraTransform.position;
                directionBetween = directionBetween.normalized;
 
                float distance = Vector3.Distance(_cameraTransform.position, transform.position);
 
                Debug.DrawRay(_cameraTransform.position, directionBetween * distance , Color.red);
                
                if(Physics.Raycast(_cameraTransform.position, directionBetween, out hitInfo, distance + 0.05f)) {
                    if(hitInfo.point != transform.position) {
                        return hitInfo.collider.GetComponent<IMovableUIElement>();
                    }
                }
            }

            return null;
        }
        
        private bool IsInRange01(float a) {
            return a > 0 && a < 1;
        }
    }
}