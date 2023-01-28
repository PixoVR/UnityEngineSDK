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
        
        private void Awake()
        {
            _boxCollider = GetComponent<BoxCollider>();
            _distanceGrabbable = GetComponent<DistanceGrabbable>();
        }

        private void OnEnable()
        {
            _distanceGrabbable.OnPull.AddListener(OnPedalPulled);
            
            _sequence = DOTween.Sequence()
                .Pause()
                .SetAutoKill(false).SetLoops(-1);

            for (int i = 0; i < 4; i++)
            {
                _sequence.Append(transform.DORotate(new Vector3(0, transform.eulerAngles.y, _pushInAngle), 1));
                _sequence.Append(transform.DORotate(new Vector3(0, transform.eulerAngles.y, 0), 1));
            }
        }

        private void OnDisable()
        {
            _sequence.Kill();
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

            switch (pedalStates.PedalState)
            {
                case PedalState.PUSH_IN:
                    _sequence.Kill();
                    transform.DORotate(new Vector3(0, transform.eulerAngles.y, _pushInAngle), 1);
                    CurrentPedalState = PedalState.PUSH_IN;
                    PedalPressed?.Invoke();
                    break;
                case PedalState.RELEASE:
                    _sequence.Kill();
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
                    _sequence.Restart();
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

