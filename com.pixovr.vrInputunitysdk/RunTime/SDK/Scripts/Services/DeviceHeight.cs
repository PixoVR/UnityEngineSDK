using UnityEngine;

namespace PixoVR.Vrinput
{
    public class DeviceHeight : MonoBehaviour
    {
        void Start()
        {
            if (this.transform.position.y < 0)
            {
                Vector3 pos = this.transform.position;
                pos.y = 0;
                this.transform.position = pos;
                this.enabled = false;
            }
        }
    }
}