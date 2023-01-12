using Autohand;
using PixoVR.Event;
using PixoVR.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace PixoVR.Vrinput
{
    public class DoorSteps : Interactable
    {
        [SerializeField] private Grabbable[] grabbable;
        [SerializeField] private HingeJoint joint;
        [SerializeField] private float minAngle;
        [SerializeField] private float maxAngle;
        [SerializeField] private UnityEvent OnOpen = new UnityEvent();
        private bool locktime;
        [SerializeField] private Rigidbody rig;
        private bool[] grabstate = new bool[2];

        private void OnEnable()
        {
            for (int i = 0; i < 2; i++)
            {
                int j = i;
                grabbable[i].onGrab.AddListener((hand, grab) => { grabstate[j] = true; }); 
                grabbable[i].onRelease.AddListener((hand, grab) =>
                {
                    grabstate[j] = false;
                });
            }
        }

        private void OnDisable()
        {
            foreach (var grab in grabbable)
            {
                grab.onGrab.RemoveAllListeners();
            }
        }

        protected void FixedUpdate()
        {
            if (locktime)
            {
                return;
            }

            if ((Mathf.Abs(joint.angle) >= minAngle) && (Mathf.Abs(joint.angle) <= maxAngle))
            {
                StartCoroutine(Waiting());
                for (int i = 0; i < grabstate.Length; i++)
                {
                    if (grabstate[i])
                    {
                        OnClickGrab(StepsId[i]);
                    }
                }

                OnOpen?.Invoke();
            }
        }

        private void OnClickGrab(ItemsEnum itemId)
        {
            rig.isKinematic = false;
            StartCoroutine(WaitAnim(itemId));
        }

        private IEnumerator WaitAnim(ItemsEnum itemId)
        {
            yield return new WaitForSeconds(1);
            if (itemId >= 0)
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = itemId
                });
            }
        }

        private IEnumerator Waiting()
        {
            locktime = true;
            yield return new WaitForSeconds(4);
            locktime = false;
        }
    }
}