using Autohand;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TeleportService : MonoBehaviour
    {
        [SerializeField] private bool debug;
        AutoHandPlayer autohand;

        private void Update()
        {
            if (debug)
            {
                debug = false;
                Teleport(new Vector3(-14.2049999f, 1.01299989f, -7.43100023f));
            }
        }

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