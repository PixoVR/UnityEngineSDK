using Autohand;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TeleportService : MonoBehaviour
    {
        [SerializeField] private bool debug;
        AutoHandPlayer autohand;

        private const float EYE_LEVEL_HEIGHT_TO_HUMAN_HEIGHT = 0.9375f;

        public float PlayerHeight { get; private set; }

        private void Update()
        {
            float playerHeight = GetPlayerHeight();

            if (playerHeight > PlayerHeight)
                PlayerHeight = playerHeight;
            
            if (debug)
            {
                debug = false;
                Teleport(new Vector3(-14.2049999f, 1.01299989f, -7.43100023f));
            }
        }

        private float GetPlayerHeight()
        {
            var groundHeight = autohand.transform.position.y;
            var eyeLevelHeight = autohand.headCamera.transform.position.y - autohand.heightOffset;

            return (eyeLevelHeight - groundHeight) / EYE_LEVEL_HEIGHT_TO_HUMAN_HEIGHT;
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