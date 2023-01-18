using System;
using Autohand;
using PixoVR.Event;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class GrabControl : MonoBehaviour
    {
        [SerializeField] private Grabbable grab;
        [SerializeField] private Rigidbody rig;
        [SerializeField] private InteractableClass interactableClass;
        private readonly float delay = 0.5f;

        private void Start()
        {
            
        }

        private void Awake()
        {
            if (interactableClass == null)
            {
                interactableClass = GetComponent<InteractableClass>();
            }

            if (rig == null)
            {
                rig = GetComponent<Rigidbody>();
            }

            if (grab == null)
            {
                grab = GetComponent<Grabbable>();
            }

            grab.onGrab.AddListener(OnGrab);
            grab.onRelease.AddListener(OnRelease);
            rig.isKinematic = true;
        }

        private void OnGrab(Hand hand, Grabbable grabComponent)
        {
            rig.isKinematic =!(interactableClass == null || interactableClass.IsActive);
//             (interactableClass != null && interactableClass.IsActive);
        }

        private void OnRelease(Hand hand, Grabbable grabComponent)
        {
            StartCoroutine(WaitLeverBack());
        }

        private IEnumerator WaitLeverBack()
        {
            grab.enabled = false;
            rig.isKinematic = false;
            yield return new WaitForSeconds(delay);
            rig.isKinematic = true;
            grab.enabled = true;
        }
    }
}