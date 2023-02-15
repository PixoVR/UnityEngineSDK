using System;
using System.Threading;
using UnityEngine;

namespace Scripts.UI.UIPositioningSystem
{
    public class VisibilityControlPoint : MonoBehaviour
    {
        private Transform _cameraTransform;

        public void Start()
        {
            _cameraTransform = CameraSource.Camera.transform;
        }

        private void Update()
        {
            var movableUIElement = PingInCameraView();
            
            if (movableUIElement != null)
            {
                movableUIElement.ProcessIntersection();
            }
        }
        
        private IMovableUIElement PingInCameraView()
        {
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

            return null;
        }
    }
}