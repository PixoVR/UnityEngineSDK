using System;
using System.Collections.Generic;
using Autohand;
using JJKeller;
using PixoVR.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PixoVR.Event
{
    [RequireComponent(typeof(RegisterItem))]
    public abstract class InteractableClass : MonoBehaviour
    {
        public ItemsEnum ItemId;
        public bool IsActive;
        public bool IsBroken;
        public bool isInspected = false;
        public ItemsEnum[] StepsId;
        [SerializeField] protected GameObject[] correctModels;
        [SerializeField] protected GameObject[] brokenModels;
        [SerializeField] private Outline _outline;
        [SerializeField] private DistanceGrabbable _distanceGrabbable;
        [SerializeField] private float _outlineDistance = 0.4f;

        private const int MinValue = 1;
        private const int MaxValue = 100;

        private bool _outlineEnabled;
        private bool _targeted;
        private bool _forceHighlighted;

        private Grabbable[] _grabbables;

        public virtual void Interactive(bool state)
        {
            IsActive = state;
            ShowModels();
        }

        public virtual void Awake()
        {
            _grabbables = GetComponentsInChildren<Grabbable>();

            for (int i = 0; i < _grabbables.Length; i++)
            {
                _grabbables[i].onHighlight.AddListener(Highlighted);
                _grabbables[i].onUnhighlight.AddListener(Unhighlight);
            }
        }

        private void Unhighlight(Hand arg0, Grabbable arg1)
        {
            _targeted = false;

            if (_outline != null && _outlineEnabled && !_forceHighlighted)
            {
                _outline.enabled = false;
            }
        }

        private void Highlighted(Hand arg0, Grabbable arg1)
        {
            _targeted = true;

            if (_outline != null && _outlineEnabled && !_forceHighlighted)
            {
                _outline.enabled = true;
            }
        }

        public virtual void Active(bool state)
        {
            IsActive = state;
        }

        protected void ShowModels()
        {
            if (correctModels.Length > 0)
            {
                correctModels[(int) ModelState.NORMAL].SetActive(true);
            }

            if ((IsBroken) && (correctModels.Length > 1))
            {
                correctModels[(int) ModelState.NORMAL].SetActive(false);

                int randIndex = Random.Range(1, correctModels.Length);

                for (int i = 1; i < correctModels.Length; i++)
                {
                    correctModels[i].SetActive(i == randIndex);
                }
            }
        }

        public virtual void Highlight(bool state, bool forceHighlighted = true)
        {
            if (_outline == null)
            {
                Debug.LogWarning("Outline is not exist");

                return;
            }

            _outlineEnabled = state;
            this._forceHighlighted = forceHighlighted;

            if (state)
            {
                _outline.enabled = _forceHighlighted || _targeted;
            }
            else
            {
                _outline.enabled = false;
            }
        }

        public void WaitForSelection()
        {
            if (_distanceGrabbable == null)
            {
                Debug.LogWarning("Grabbable is not exist");

                return;
            }

            _distanceGrabbable.StartTargeting.AddListener(OnStartTargeting);

            _distanceGrabbable.StopTargeting.AddListener(OnStopTargeting);
        }

        private void OnStartTargeting(Hand hand, Grabbable grabbable)
        {
            Highlighted(hand,grabbable);
        }

        private void OnStopTargeting(Hand hand, Grabbable grabbable)
        {
            Unhighlight(hand,grabbable);
        }

        public virtual void OpenInspectionMenu(string quizId)
        { }

        public virtual void OpenInteractionMenu()
        { }

        public virtual void PrepareInspectionReport(List<InteractableClass> interactables)
        { }

        public virtual void SetDefaultState()
        { }

        public virtual void GenerateBreakdown(int percentBroke)
        {
            IsBroken = Random.Range(MinValue, MaxValue) <= percentBroke;
        }

        public virtual void PlayForwardAnimation(bool playForward, Action callback)
        {
            callback?.Invoke();
        }

        public virtual void Execute()
        {
            EventBetter.Raise(
                              new TriggeredItemEvent()
                              {
                                  item = ItemId
                              }
                             );
        }

        public virtual void ActivateSetCallback(Action callback)
        { }

        public virtual void TurnOnOffState(bool turnOn)
        { }

        public virtual void RepairElement()
        {
            IsBroken = false;
            isInspected = true;
            ShowModels();
        }

        public virtual void SetInspected()
        {
            isInspected = true;
        }
    }

    public enum ModelState
    {
        NORMAL = 0,
        BROKEN
    }
}