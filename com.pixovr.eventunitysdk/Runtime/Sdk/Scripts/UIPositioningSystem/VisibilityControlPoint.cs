using System;
using System.Threading;
using UnityEngine;

namespace Scripts.UI.UIPositioningSystem
{
    public class VisibilityControlPoint : MonoBehaviour
    {
        private Camera _camera;
        private Transform _cameraTransform;

        public void Start()
        {
            _camera = CameraSource.Camera;
            _cameraTransform = CameraSource.Camera.transform;
        }

        public void Update()
        {
            Debug.Log("Visiability point is work");
            var movableUIElement = PingInCameraView();
            
            if (movableUIElement != null)
            {
                movableUIElement.ProcessIntersection();
            }
        }
        
        private IMovableUIElement PingInCameraView()
        {
            // Vector3 viewport = _camera.WorldToViewportPoint(transform.position);
            // bool inCameraFrustum = IsInRange01(viewport.x) && IsInRange01(viewport.y);
            // bool inFrontOfCamera = viewport.z > 0;
            //
            // if (inCameraFrustum && inFrontOfCamera)
            // {
                RaycastHit hitInfo;
                bool objectBlockingPoint = false;
 
                Vector3 directionBetween = transform.position - _cameraTransform.position;
                directionBetween = directionBetween.normalized;
 
                float distance = Vector3.Distance(_cameraTransform.position, transform.position);
 
                if(Physics.Raycast(_cameraTransform.position, directionBetween, out hitInfo, distance + 0.05f)) {
                    if(hitInfo.point != transform.position) {
                        return hitInfo.collider.GetComponent<IMovableUIElement>();
                    }
                }    
            //}

            return null;
        }
        
        private bool IsInRange01(float a) {
            return a > 0 && a < 1;
        }
    }
}