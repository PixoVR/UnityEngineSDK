using Autohand;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TeleportService : MonoBehaviour
    {
        private AutoHandPlayer _autohand;

        private void Awake()
        {
            ServiceLocator.Register(this);

            _autohand = GetComponent<AutoHandPlayer>();
        }

        private void OnDestroy()
        {
            ServiceLocator.Unregister(this);
        }

        public void Teleport(Vector3 pos)
        {
            Teleport(pos, Camera.main.transform.rotation);
        }

        public void Teleport(Vector3 pos, Quaternion rot)
        {
            _autohand.SetPosition(pos, rot);
            _autohand.Recenter();
        }
    }
}