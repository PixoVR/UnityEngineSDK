using Autohand;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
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

        public event Action<PedalState> OnCompleteAction;

        public event Action PedalPartiallyEngaged;

        public event Action PedalPumped;

        public event Action PedalPumpedUp;

        public event Action PedalPumpedDown;

        public float Value => CalculateCurrentValue();

        public PedalState CurrentPedalState { get; private set; } = PedalState.RELEASE;

        private PedalActionsSequencesFactory _pedalActionsSequencesFactory;
        protected Sequence _sequence;

        protected virtual void Awake()
        {
            _boxCollider = GetComponent<BoxCollider>();
            _distanceGrabbable = GetComponent<DistanceGrabbable>();
            _pedalActionsSequencesFactory = new PedalActionsSequencesFactory(transform, _pushInAngle);
        }

        private void OnEnable()
        {
            _distanceGrabbable.OnPull.AddListener(OnPedalPulled);
        }

        protected virtual void OnDisable()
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

        public void Release()
        {
            RunPedalAction(PedalState.RELEASE);
        }

        public virtual void OnActionButtonClicked(PedalStates pedalStates)
        {
            _pedalActionPanel.gameObject.SetActive(false);

            RunPedalAction(pedalStates.PedalState);

            _pedalActionPanel.ActionButtonClicked -= OnActionButtonClicked;
        }

        private void RunPedalAction(PedalState pedalState)
        {
            _sequence?.Kill();

            var pedalSubStatesActions = new Dictionary<PedalSubState, Action>
            {
                { PedalSubState.PumpDown, OnPedalPumpedDown },
                { PedalSubState.PumpUp, OnPedalPumpedUp }
            };

            _sequence = _pedalActionsSequencesFactory.GetSequence(pedalState, () =>
            {
                OnCompleteAction?.Invoke(pedalState);
            }, pedalSubStatesActions);

            CurrentPedalState = pedalState;
            _sequence.Play();
            GeneratePedalActionEvent(pedalState);
        }

        private void GeneratePedalActionEvent(PedalState pedalState)
        {
            switch (pedalState)
            {
                case PedalState.PUSH_IN:
                    PedalPressed?.Invoke();
                    break;
                case PedalState.RELEASE:
                    PedalReleased?.Invoke();
                    break;
                case PedalState.PARTIALLY_ENGAGE:
                    PedalPartiallyEngaged?.Invoke();
                    break;
                case PedalState.PUMP:
                    PedalPumped?.Invoke();
                    break;
                default:
                    break;
            }
        }
        
        private float CalculateCurrentValue()
        {
            var angle = transform.eulerAngles.z;
            return angle / _pushInAngle;
        }

        private void OnPedalPumpedDown()
        {
            PedalPumpedDown?.Invoke();
        }

        private void OnPedalPumpedUp()
        {
            PedalPumpedUp?.Invoke();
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

    public enum PedalSubState
    {
        PumpDown,
        PumpUp,
    }
}

