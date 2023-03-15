using UnityEngine;

namespace Scripts.UI.UIPositioningSystem
{
    public class CameraSource : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        public static Camera Camera { get; private set; }

        private void Awake()
        {
            Camera = _camera;
        }
    }
}