using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class HeadCollision : InteractableClass
    {
        private Transform cam;

        public override void Awake()
        {
            base.Awake();
            cam = Camera.main.transform;
        }

     /*   public override void Interactive(bool state)
        {
            IsActive = true;
            model[0].gameObject.SetActive(state);
        }*/

        private void Update()
        {
            if (!IsActive)
            {
                return;
            }
            if (cam.position.y < correctModels[0].transform.position.y)
            {
                IsActive = false;
                correctModels[0].gameObject.SetActive(false);
                Execute();
            }
        }
    }
}
