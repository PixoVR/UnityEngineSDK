using DG.Tweening;
using UnityEngine;

namespace PixoVR.Event
{
    public class TruckDoor : MonoBehaviour
    {
        [SerializeField]
        private float _openAngle;

        private void Start()
        {
            Open();
        }

        public void Open()
        {
            transform.DORotate(new Vector3(0, _openAngle, 0), 1f);
        }

        public void Close()
        {
            transform.DORotate(new Vector3(0, 0, 0), 1f);
        }
    }
}
