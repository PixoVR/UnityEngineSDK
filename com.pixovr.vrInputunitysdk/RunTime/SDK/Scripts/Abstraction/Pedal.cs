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

        public PedalState CurrentPedalState { get; private set; } = PedalState.RELEASE;

        private Sequence _sequence;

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


        public virtual void OnActionButtonClicked(PedalStates pedalStates)
        {
            _pedalActionPanel.gameObject.SetActive(false);

            var pumpSequence = DOTween.Sequence()
             .Pause()
             .SetAutoKill(false)
              .SetLoops(-1);

            pumpSequence.Append(transform.DORotate(new Vector3(0, transform.eulerAngles.y, _pushInAngle), 1).OnComplete(() =>
            {
                PedalPumpedDown?.Invoke();
            }
            ));

            pumpSequence.Append(transform.DORotate(new Vector3(0, transform.eulerAngles.y, 0), 1).OnComplete(() =>
            {
                PedalPumpedUp?.Invoke();
            }));


            switch (pedalStates.PedalState)
            {
                case PedalState.PUSH_IN:
                    _sequence.Kill();
                    transform.DORotate(new Vector3(0, transform.eulerAngles.y, _pushInAngle), 1);
                    CurrentPedalState = PedalState.PUSH_IN;
                    PedalPressed?.Invoke();
                    pumpSequence.Kill();
                    break;
                case PedalState.RELEASE:
                    pumpSequence.Kill();
                    transform.DORotate(new Vector3(0, transform.eulerAngles.y, 0), 1)
                        .OnComplete(() =>
                        {
                            OnCompleteReleased?.Invoke();
                        });
                    CurrentPedalState = PedalState.RELEASE;
                    PedalReleased?.Invoke();
                    break;
                case PedalState.PARTIALLY_ENGAGE:
                    transform.DORotate(new Vector3(0, transform.eulerAngles.y, _pushInAngle / 2), 1);
                    CurrentPedalState = PedalState.PARTIALLY_ENGAGE;
                    PedalPartiallyEngaged?.Invoke();
                    break;
                case PedalState.PUMP:
                    CurrentPedalState = PedalState.PUMP;
                    PedalPumped?.Invoke();
                    pumpSequence.Restart();
                    break;
                default:
                    break;
            }

            _pedalActionPanel.ActionButtonClicked -= OnActionButtonClicked;
        }
    }

    public class PedalStates
    {
        public string Name;
        public PedalState PedalState;
    }

    public enum PedalState
    {
        PUSH_IN,
        RELEASE,
        PARTIALLY_ENGAGE,
        PUMP
    }
}

