using Autohand;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TeleportService : MonoBehaviour
    {
        private AutoHandPlayer autohand;

        private void Awake()
        {
            ServiceLocator.Register(this);

            autohand = GetComponent<AutoHandPlayer>();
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
            autohand.SetPosition(pos, rot);
            autohand.Recenter();
        }
    }
}