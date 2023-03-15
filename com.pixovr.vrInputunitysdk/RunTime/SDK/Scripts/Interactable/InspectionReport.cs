using System;
using System.Collections.Generic;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class InspectionReport : InteractableClass
    {
        [Space] [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private List<InspectionReportCheckMark> _checkMarksList;
        [SerializeField] private GameObject _satisfactoryCheckMark;
        [SerializeField] private NearWaypoint _nearWaypoint;
        [SerializeField] private Button _finishInspection;
        [SerializeField] private bool _useNearWaipoint;

        private StepManager _stepManager;
        private void OnEnable()
        {
            _finishInspection.onClick.AddListener(OnFinishButtonClick);
        }

        private void OnDisable()
        {
            _finishInspection.onClick.RemoveListener(OnFinishButtonClick);
        }

        public void Start()
        {
            _stepManager = ServiceLocator.Resolve<StepManager>();
        }

        private void OnFinishButtonClick()
        {
            EventBetter.Raise(
                new TriggeredItemEvent()
                {
                    item = ItemId
                }
            );

            Interactive(false);
        }

        public override void Interactive(bool state)
        {
            if (state) SetCheckMarksOnReport();
            IsActive = state;
            _canvasGroup.alpha = state ? 1 : 0;
            _canvasGroup.blocksRaycasts = state;
            _canvasGroup.interactable = state;

            if (state && _useNearWaipoint)
            {
                _nearWaypoint.CheckNearestPoint();
            }
        }


        public void SetCheckMarksOnReport()
        {
            _satisfactoryCheckMark.SetActive(true);
            
            foreach (var mark in _checkMarksList)
            {
                if (mark.State == InspectionReportCheckMark.CheckMarkState.Off)
                {
                    foreach (var itemId in mark.ItemsList)
                    {
                        var interactableItem = _stepManager.GetGameObjectByID(itemId);

                        if (interactableItem.IsBroken && interactableItem.isInspected)
                        {
                            mark.SetState(InspectionReportCheckMark.CheckMarkState.On);
                            _satisfactoryCheckMark.SetActive(false);
                        }
                    }
                }
            }
        }


        public override void PrepareInspectionReport(List<InteractableClass> interactables)
        {
            for (int i = 1; i < interactables.Count; i++)
            {
                //we need mark only broken inspected elements
                if (!interactables[i].IsBroken || !interactables[i].isInspected) continue;

                foreach (var mark in _checkMarksList)
                {
                    if (mark.State == InspectionReportCheckMark.CheckMarkState.Off)
                    {
                        foreach (var itemId in mark.ItemsList)
                        {
                            if (interactables[i].ItemId == itemId)
                            {
                                mark.SetState(InspectionReportCheckMark.CheckMarkState.On);
                            }
                        }
                    }
                }
            }

            foreach (var mark in _checkMarksList)
            {
                if (mark.State == InspectionReportCheckMark.CheckMarkState.On)
                {
                    _satisfactoryCheckMark.SetActive(false);
                }
            }
        }

        #region Test

        [ContextMenu("Show")]
        public void Show()
        {
            Interactive(true);
        }
        
        [ContextMenu("Hide")]
        public void Hide()
        {
            Interactive(false);
        }

        #endregion
    }
}