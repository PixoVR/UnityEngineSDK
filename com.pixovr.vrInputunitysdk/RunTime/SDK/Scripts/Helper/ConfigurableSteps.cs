using System;
using Autohand;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

namespace PixoVR.Vrinput
{
    [RequireComponent(typeof(ConfigurableJoint))]
    [System.Serializable]
    public class LeverStep
    {
        public Vector2 steps;
        public bool fixPosition;
        public bool status;
    }

    public class ConfigurableSteps : MonoBehaviour
    {
        private ConfigurableJoint confJoint;
        private InteractableClass interactable;
        [SerializeField] private LeverStep[] steps = new LeverStep[0];
        [SerializeField] private float delta = 5;
        [SerializeField] private float debugdelta;
        public Action[] StepEvents = Array.Empty<Action>();
        [SerializeField] private int oldStep = -1;
        [SerializeField] private Grabbable grab;
        private Rigidbody rig;
        [SerializeField] private float delay = 1f;
        private bool isgrabbed;
        [SerializeField] Vector2 mycoods;
        [SerializeField] private bool grabControl = true;

        private void Awake()
        {
            interactable = GetComponent<InteractableClass>();
            rig = GetComponent<Rigidbody>();
            confJoint = confJoint == null ? GetComponent<ConfigurableJoint>() : confJoint;
            grab = grab == null ? GetComponent<Grabbable>() : grab;
            FixLimit();
            rig.isKinematic = grabControl;
        }

        private void SetIsGrabbed(Hand hand, Grabbable grab)
        {
            if (!interactable.IsActive)
            {
                return;
            }

            StopCoroutine(WaitLeverBack());
            isgrabbed = true;
            rig.isKinematic = !interactable.IsActive;
        }

        private void ClearIsGrabbed(Hand hand, Grabbable grab)
        {
            if (!interactable.IsActive)
            {
                return;
            }

            isgrabbed = false;
            StartCoroutine((WaitLeverBack()));
        }

        private IEnumerator WaitLeverBack()
        {
            rig.isKinematic = false;
            yield return new WaitForSeconds(delay);
            rig.isKinematic = true;// isgrabbed; //if cancel
        }

        private void OnEnable()
        {
            if (!grabControl)
            {
                return;
            }

            if (grab != null)
            {
                grab.onGrab.AddListener(SetIsGrabbed);
                grab.onRelease.AddListener(ClearIsGrabbed);
            }
        }

        private void OnDisable()
        {
            if (!grabControl)
            {
                return;
            }

            if (grab != null)
            {
                grab.onGrab.RemoveListener(SetIsGrabbed);
                grab.onRelease.RemoveListener(ClearIsGrabbed);
            }
        }

        private void FixLimit()
        {
            for (int i = 0; i < steps.Length; i++)
            {
                steps[i].steps.x = Conv360(steps[i].steps.x);
                steps[i].steps.y = Conv360(steps[i].steps.y);
            }
        }

        private float Conv360(float x)
        {
            if (x < 0)
                x += 360;
            return x;
        }

        private Vector3 Conv360(Vector3 vectorA)
        {
            if (vectorA.x < 0)
                vectorA.x += 360;
            if (vectorA.y < 0)
                vectorA.y += 360;
            if (vectorA.z < 0)
                vectorA.z += 360;
            return vectorA;
        }

        void Update()
        {
            Vector3 localRot = Conv360(-transform.localEulerAngles);
            mycoods = new Vector2(localRot.x, localRot.z);
            bool changed = false;
            int newState = -1;
            for (int i = 0; i < steps.Length; i++)
            {
                steps[i].status = false;
                if (steps[i].steps.x >= Conv360(localRot.x - delta) && (steps[i].steps.x != 0) &&
                    (steps[i].steps.x <= Conv360(localRot.x + delta)))
                {
                    debugdelta = steps[i].steps.x;
                    confJoint.targetRotation = Quaternion.Euler(steps[i].steps.x, confJoint.targetRotation.y,
                        confJoint.targetRotation.z);
                    newState = i;

                    if ((oldStep != i))
                    {
                        oldStep = i;
                        if (StepEvents.Length >= i)
                        {
                            StepEvents[i]?.Invoke();
                        }
                    }
                }
                else if (steps[i].steps.y >= Conv360(localRot.z - delta) && (steps[i].steps.y != 0) &&
                         (steps[i].steps.y <= Conv360(localRot.z + delta)))
                {
                    debugdelta = steps[i].steps.y;
                    confJoint.targetRotation = Quaternion.Euler(confJoint.targetRotation.x, confJoint.targetRotation.y,
                        steps[i].steps.y);
                    // steps[i].status = true;
                    newState = i;


                    if ((oldStep != i)) //&&(oldStep>=0)
                    {
                        oldStep = i;
                        if ((StepEvents.Length > i) && (StepEvents.Length > 0))
                        {
                            StepEvents[i]?.Invoke();
                        }
                    }
                }
            }

            if ((newState >= 0) && (steps[newState].fixPosition))
            {
                steps[newState].status = true;
                // stepEvents[newState]?.Invoke();
                changed = true;
            }

            if (!changed)
            {
                confJoint.targetRotation = Quaternion.Euler(0, 0, 0);
                //   oldStep = -1;
            }
        }
    }
}