using System;
using System.Collections.Generic;
using Autohand;
using JJKeller;
using PixoVR.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PixoVR.Event
{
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

        private const int MinValue = 1;
        private const int MaxValue = 100;

        private Grabbable[] _grabbables;
        private bool _waitingForSelection;

        public virtual void Interactive(bool state)
        {
            IsActive = state;
            ShowModels();
        }

        public virtual void Awake()
        {
            _grabbables = GetComponentsInChildren<Grabbable>();
        }

        public virtual void Start()
        {
            if (!StepManager.isListen)
            {
                EventBetter.Listen(this, (WaitStepManager msg) => { Register(); });
            }
            else
            {
                Register();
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
                correctModels[(int)ModelState.NORMAL].SetActive(true);
            }

            if ((IsBroken) && (correctModels.Length > 1))
            {
                correctModels[(int)ModelState.NORMAL].SetActive(false);

                int randIndex = Random.Range(1, correctModels.Length);

                for (int i = 1; i < correctModels.Length; i++)
                {
                    correctModels[i].SetActive(i == randIndex);
                }
            }
        }

        public virtual void Highlight(bool state)
        {
            if (_outline == null)
            {
                Debug.LogWarning("Outline is not exist");

                return;
            }

            _outline.enabled = state;
        }

        public void WaitForSelection()
        {
            if (!_waitingForSelection)
            {
                _waitingForSelection = true;

                if (_distanceGrabbable == null && _grabbables == null)
                {
                    Debug.LogWarning("Grabbable is not exist");

                    return;
                }

                _distanceGrabbable?.StartTargeting.AddListener(OnStartTargeting);

                _distanceGrabbable?.StopTargeting.AddListener(OnStopTargeting);

                for (int i = 0; i < _grabbables?.Length; i++)
                {
                    _grabbables[i].onHighlight.AddListener(OnStartTargeting);
                    _grabbables[i].onUnhighlight.AddListener(OnStopTargeting);
                }
            }
        }

        public void TurnOffWaitForSelection()
        {
            if (_waitingForSelection)
            {
                _waitingForSelection = false;

                if (_distanceGrabbable == null && _grabbables == null)
                {
                    Debug.LogWarning("Grabbable is not exist");

                    return;
                }

                _distanceGrabbable?.StartTargeting.RemoveListener(OnStartTargeting);

                _distanceGrabbable?.StopTargeting.RemoveListener(OnStopTargeting);

                for (int i = 0; i < _grabbables?.Length; i++)
                {
                    _grabbables[i].onHighlight.RemoveListener(OnStartTargeting);
                    _grabbables[i].onUnhighlight.RemoveListener(OnStopTargeting);
                }
            }
        }

        private void OnStartTargeting(Hand hand, Grabbable grabbable)
        {
            Highlight(true);
        }

        private void OnStopTargeting(Hand hand, Grabbable grabbable)
        {
            Highlight(false);
        }

        public virtual void OpenInspectionMenu(string quizId)
        {
        }

        public virtual void OpenInteractionMenu()
        {
        }

        public virtual void PrepareInspectionReport(List<InteractableClass> interactables)
        {
        }

        public virtual void SetDefaultState()
        {
        }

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
        {
        }

        public virtual void TurnOnOffState(bool turnOn)
        {
        }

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

        private void Register()
        {
            if (ItemId >= 0)
            {
                Register(ItemId, this);
            }

            foreach (var item in StepsId)
            {
                if (item != ItemId)
                {
                    Register(item, this);
                }
            }
        }

        public void Register(ItemsEnum itemId, InteractableClass interactableClassItem)
        {
            if ((int)itemId < 0)
            {
                return;
            }

            EventBetter.Raise(new ItemInformation()
            {
                Item = itemId,
                InteractableClass = interactableClassItem
            });
        }
    }

    public enum ModelState
    {
        NORMAL = 0,
        BROKEN
    }
}