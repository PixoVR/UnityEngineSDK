using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.Events;

namespace PixoVR.Vrinput
{
    public class DoorOpenAngle : MonoBehaviour
    {
        [SerializeField] private Vector2 angleMin;
        [SerializeField] private UnityEvent OnValue;
        private bool IsStop;

        private void Update()
        {
            if (IsStop)
            {
                return;
            }

            if (transform.rotation.eulerAngles.y >= angleMin.x &&
                transform.rotation.eulerAngles.y <= angleMin.y)
            {
                IsStop = true;
                OnValue.Invoke();
            }
        }
    }
}