using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PlayerDontDestroy : MonoBehaviour
    {
        private void Awake()
        {
            DontDestroyOnLoad(transform.gameObject);
        }
    }
}