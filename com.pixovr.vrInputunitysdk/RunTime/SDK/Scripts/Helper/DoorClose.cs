using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class DoorClose : InteractableClass
    {
        public Rigidbody body;
        private Vector3 closedPosition;
        private Quaternion closedRotation;
        [SerializeField] private Rigidbody[] rigs;
        
        public override void Start()
        {
            base.Start();
            closedPosition = transform.position;
            closedRotation = transform.rotation;
        }

        public override void PlayForwardAnimation(bool playForward,Action callback)
        {
            transform.position = closedPosition;
            transform.rotation = closedRotation;
            body.isKinematic = true;

            StartCoroutine(WaitLock());
            callback?.Invoke();
        }

        IEnumerator WaitLock()
        {
            yield return new WaitForSeconds(1);
            foreach (var rigItem in rigs)
            {
                rigItem.isKinematic = true;
            } 
        }
    }
}
