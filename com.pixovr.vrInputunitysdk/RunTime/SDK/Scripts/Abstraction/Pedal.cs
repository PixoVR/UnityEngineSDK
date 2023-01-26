using Autohand;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    [RequireComponent(typeof(DistanceGrabbable))]
    [RequireComponent(typeof(BoxCollider))]
    public abstract class Pedal : MonoBehaviour
    {
        private DistanceGrabbable _distanceGrabbable;
        private BoxCollider _boxCollider;

        [SerializeField] protected PedalActionsPanel _pedalActionPanel;

        [SerializeReference] protected int _pushInAngle;

        public event Action PedalSelected;

        public event Action PedalPressed;

        public event Action PedalReleased;

        public event Action OnCompleteReleased;

        public event Action PedalPartiallyEngaged;

        public event Action PedalPumped;

        public event Action PedalPumpedUp;

        public event Action PedalPumpedDown;

        private void Awake()
        {
            _boxCollider = GetComponent<BoxCollider>();
            _distanceGrabbable = GetComponent<DistanceGrabbable>();
        }

        private void OnEnable()
        {
            _distanceGrabbable.OnPull.AddListener(OnPedalPulled);
        }

        private void OnDisable()
        {
            _distanceGrabbable.OnPull.RemoveListener(OnPedalPulled);
        }

        public void SetInteractionStatus(bool state)
        {
            _boxCollider.enabled = state;
            _distanceGrabbable.enabled = state;
        }

        public virtual void OnPedalPulled(Hand hand, Grabbable grabbable)
        {
            _pedalActionPanel.gameObject.SetActive(true);
            PedalSelected?.Invoke();
            _pedalActionPanel.ActionButtonClicked += OnActionButtonClicked;
        }

        public virtual void OnActionButtonClicked(PedalAction pedalAction)
        {
            _pedalActionPanel.gameObject.SetActive(false);

            var pumpSequence = DOTween.Sequence()
                .Pause()
                .SetAutoKill(false)
                .SetLoops(-1);

            for (int i = 0; i < 4; i++)
            {
                pumpSequence.Append(transform.DORotate(new Vector3(0, transform.eulerAngles.y, _pushInAngle), 1)).OnComplete(() =>
                {
                    PedalPumpedDown?.Invoke();
                });

                pumpSequence.Append(transform.DORotate(new Vector3(0, transform.eulerAngles.y, 0), 1)).OnComplete(() =>
                {
                    PedalPumpedUp?.Invoke();
                });
            }

            switch (pedalAction.ActionState)
            {
                case ActionState.PUSH_IN:
                    transform.DORotate(new Vector3(0, transform.eulerAngles.y, _pushInAngle), 1);
                    PedalPressed?.Invoke();
                    pumpSequence.Kill();
                    break;
                case ActionState.RELEASE:
                    pumpSequence.Kill();
                    transform.DORotate(new Vector3(0, transform.eulerAngles.y, 0), 1)
                        .OnComplete(() =>
                        {
                            OnCompleteReleased?.Invoke();
                        });
                    PedalReleased?.Invoke();
                    break;
                case ActionState.PARTIALLY_ENGAGE:
                    transform.DORotate(new Vector3(0, transform.eulerAngles.y, _pushInAngle / 2), 1);
                    PedalPartiallyEngaged?.Invoke();
                    break;
                case ActionState.PUMP:
                    PedalPumped?.Invoke();
                    pumpSequence.Restart();
                    break;
                default:
                    break;
            }

            _pedalActionPanel.ActionButtonClicked -= OnActionButtonClicked;
        }
    }
}