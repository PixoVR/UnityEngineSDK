using Autohand;
using DG.Tweening;
using System;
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

        public PedalState CurrentPedalState { get; private set; } = PedalState.RELEASE;

        private PedalActionsSequencesFactory _pedalActionsSequencesFactory;
        private Sequence _sequence;
        
        private void Awake()
        {
            _boxCollider = GetComponent<BoxCollider>();
            _distanceGrabbable = GetComponent<DistanceGrabbable>();
            _pedalActionsSequencesFactory = new PedalActionsSequencesFactory(transform, _pushInAngle);
        }

        private void OnEnable()
        {
            _distanceGrabbable.OnPull.AddListener(OnPedalPulled);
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

        public void Release()
        {
            RunPedalAction(PedalState.RELEASE);
        }

        public void OnActionButtonClicked(PedalStates pedalStates)
        {
            _pedalActionPanel.gameObject.SetActive(false);

            RunPedalAction(pedalStates.PedalState);

            _pedalActionPanel.ActionButtonClicked -= OnActionButtonClicked;
        }

        private void RunPedalAction(PedalState pedalState)
        {
            _sequence?.Kill();
            _sequence = _pedalActionsSequencesFactory.GetSequence(pedalState, () =>
            {
                OnCompleteAction?.Invoke(pedalState);
            });
            CurrentPedalState = pedalState;
            _sequence.Play();
            GeneratePedalActionEvent(pedalState);
        }

        private void GeneratePedalActionEvent(PedalState pedalState)
        {
            switch (pedalState)
            {
                case PedalState.PUSH_IN: PedalPressed?.Invoke();
                    break;
                case PedalState.RELEASE: PedalReleased?.Invoke();
                    break;
                case PedalState.PARTIALLY_ENGAGE: PedalPartiallyEngaged?.Invoke();
                    break;
                case PedalState.PUMP: PedalPumped?.Invoke();
                    break;
                default:
                    break;
            }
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

