using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PixoVR.Core;
using UnityEngine;

namespace PicoVR.Event
{
    public class StepManager : MonoBehaviour
    {
        public static bool isListen = false;
        [SerializeField] private StepsData _stepsData;
        [SerializeField] private VoiceOverData _voiceOverData;
        private StepItem _stepItemData;
        private string _currentStepID;
        private string _idVoiceOverWrongAction;

        private Dictionary<ItemsEnum, InteractableClass> dictionaryOfItems =
            new Dictionary<ItemsEnum, InteractableClass>();

        private List<ItemsEnum> listOfTrigeredItems;

        private bool _isLastFunctionInStep;

        private void Awake()
        {
            EventBetter.Listen(this, (ItemInformation msg) => RegisterItems(msg.item, msg.interactableClass));

            isListen = true;
            _isLastFunctionInStep = false;
            EventBetter.Raise(new WaitStepManager()
            {
                isStart = true,
            });
            // EventBetter.Listen(this, (TriggeredItemEvent msg) => RegisterTriggeredItems(msg.item));

            _stepItemData = _stepsData.GetStepItem();
            _currentStepID = _stepItemData.stepID;
            _idVoiceOverWrongAction = _stepItemData.voiceOverIDWrongAction;
        }

        IEnumerator Start()
        {
            yield return new WaitForSeconds(2);
            StartScenario();
        }

        public InteractableClass GetGameObjectByID(ItemsEnum itemId)
        {
            return dictionaryOfItems.GetValueOrDefault(itemId);
        }

        private void StartScenario()
        {
            StartFunction(_stepsData.GetStepItem());
        }

        private void StartFunction(StepItem stepItem)
        {
            if (stepItem.waitForUserAction)
            {
                for (int i = 0; i < stepItem.nextSteps.Count; i++)
                {
                    EventBetter.Unlisten<ItemInformation>(this);
                }
            }

            _currentStepID = _stepItemData.stepID;
            _idVoiceOverWrongAction = _stepItemData.voiceOverIDWrongAction;

            for (int i = 0; i < stepItem.functionsStep.Count; i++)
            {
                if ((stepItem.functionsStep.Count - i) == 1)
                {
                    _isLastFunctionInStep = true;
                }

                switch (stepItem.functionsStep[i].function)
                {
                    case Function.PlayVoiceOver:
                        PlayStep(new PlayVoiceOver(), stepItem, stepItem.functionsStep[i]);
                        break;
                    case Function.ActivateObject:
                        PlayStep(new ActivateObject(), stepItem, stepItem.functionsStep[i]);
                        break;
                    case Function.HighlightObjects:
                        PlayStep(new HighlightObject(), stepItem, stepItem.functionsStep[i]);
                        break;
                    case Function.GrableObject:
                        PlayStep(new GrableObject(), stepItem, stepItem.functionsStep[i]);
                        break;
                    case Function.ActivateAndHighlight:
                        PlayStep(new ActivateAndHighlight(), stepItem, stepItem.functionsStep[i]);
                        break;
                    case Function.DeactivateAndHighlight:
                        PlayStep(new DeactivateAndHighlight(), stepItem, stepItem.functionsStep[i]);
                        break;
                    default:
                        Debug.Log("");
                        break;
                }
            }


            if (stepItem.waitForUserAction)
            {
                EventBetter.Listen(this, (TriggeredItemEvent msg) => RegisterTriggeredItems(msg.item));
            }
            else
            {
                StartFunction(_stepsData.GetStepItem(stepItem.nextSteps[0]));
                EventBetter.Unlisten<TriggeredItemEvent>(this);
            }
        }

        public void PlayStep(IStep step, StepItem stepItem, StepFunction function)
        {
            List<InteractableClass> listGameObjects = new List<InteractableClass>();
            foreach (var item in function.itemsForAction)
            {
                listGameObjects.Add(dictionaryOfItems[item]);
            }

            if (function.delayAfterStart != 0 || function.delayBeforeStart != 0)
            {
                PlayStepAsync(step, stepItem, function, listGameObjects);
            }
            else
            {
                if (_isLastFunctionInStep)
                {
                    step.StartStep(stepItem, function, listGameObjects);
                }
            }
        }

        async public void PlayStepAsync(IStep step, StepItem stepItem, StepFunction function,
            List<InteractableClass> listGameObjects)
        {
            await Task.Delay(TimeSpan.FromSeconds(function.delayBeforeStart));

            step.StartStep(stepItem, function, listGameObjects);

            await Task.Delay(TimeSpan.FromSeconds(function.delayAfterStart));

            if (_isLastFunctionInStep)
            {
                StartFunction(_stepsData.GetStepItem(stepItem.nextSteps[0]));
            }
        }


        public void RegisterItems(ItemsEnum item, InteractableClass interactableClass)
        {
            Debug.Log("Registered item : " + item.ToString());
            dictionaryOfItems.Add(item, interactableClass);
        }

        public void RegisterTriggeredItems(ItemsEnum item)
        {
            Debug.Log("RegisterClickOnItems  item : " + item.ToString());
            var stepItem = _stepsData.GetStepItem(_currentStepID);
            var items = stepItem.functionsStep.Last().itemsForAction;
            for (int i = 0; i < items.Count; i++)
            {
                if (item == items[i])
                {
                    StartFunction(_stepsData.GetStepItem(stepItem.nextSteps[i]));
                }
            }


            listOfTrigeredItems.Add(item);
        }

        public Dictionary<ItemsEnum, InteractableClass> ReturnItemsDictionary(ItemsEnum item,
            InteractableClass gameObject)
        {
            return new Dictionary<ItemsEnum, InteractableClass>();
        }

        public InteractableClass GetGameObjectByItemID(ItemsEnum itemID)
        {
            return dictionaryOfItems[itemID];
        }
    }

    [System.Serializable]
    public enum ItemsEnum
    {
        StartPosition = 0,
        LaserToolRh = 1, //right hand
        LaserToolLh = 2,
        TeleportMarkerDoor01 = 3,
        Door01HandleOutside = 4,
        LeverTurnSignal = 5,
        Door01HandleInside = 6,
        TeleportMarkerLB = 7, //Left Back
        LeftTurnSignalIndicator = 8,
        LeftTurnSignalLampFront = 9,
        LeftTurnSignalLampBack = 10,
        RightTurnSignalIndicator = 11,
        RightTurnSignalLampFront = 12,
        RightTurnSignalLampBack = 13,
        TowardsLampLeft = 14,
        TowardsLampRight = 15,
        SidelightLeft = 16,
        SidelightRight = 17,
        BrakeHandle = 18,
        BrakeLightLeft = 19,
        BrakeLightRight = 20,
        MenuButton = 21,
        ReportUI = 22,
        CheckmarkHeadLight = 23,
        Item00 = 24,
        Item01 = 25,
        Item12 = 26,
        Item13 = 27,
        Item14 = 28,
        Item15 = 29
    }
}