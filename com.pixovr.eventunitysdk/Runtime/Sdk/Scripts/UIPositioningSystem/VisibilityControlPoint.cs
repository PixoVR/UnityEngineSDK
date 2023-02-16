using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.UI.UIPositioningSystem
{
    public class VisibilityControlPoint : MonoBehaviour
    {
        private Camera _camera;
        private Transform _cameraTransform;
        [SerializeField] private TMP_Text _text;

        private const string UI_LAYER_NAME = "UI";

        public void Start()
        {
            _camera = CameraSource.Camera;
            _cameraTransform = CameraSource.Camera.transform;
        }

        private int intesectionCount;
        public void Update()
        {
            var movableUIElement = PingInCameraView();
            
            if (movableUIElement != null)
            {
                intesectionCount++;
                _text.SetText("movableUIElement " + intesectionCount);
                movableUIElement.ProcessIntersection();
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
                
                var layer_mask = LayerMask.GetMask(UI_LAYER_NAME);
                
                if(Physics.Raycast(_cameraTransform.position, directionBetween, out hitInfo, distance + 0.05f, layer_mask)) {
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