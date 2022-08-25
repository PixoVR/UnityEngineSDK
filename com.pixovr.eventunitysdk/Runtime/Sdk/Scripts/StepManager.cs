using System;
using System.Collections;
using System.Collections.Generic;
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

        private void Awake()
        {
            
            EventBetter.Listen(this, (ItemInformation msg) => RegisterItems(msg.item, msg.interactableClass));
            
            isListen = true;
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

            List<InteractableClass> listGameObjects = new List<InteractableClass>();
            foreach (var item in stepItem.functionStep.itemsForActivate)
            {
                listGameObjects.Add(dictionaryOfItems[item]);
            }

            switch (stepItem.functionStep.function)
            {
                case Function.PlayVoiceOver:
                    PlayStep(new PlayVoiceOver(), stepItem);
                    break;
                case Function.ActivateObject:
                    PlayStep(new ActivateObject(), stepItem, listGameObjects);
                    break;
                case Function.HighlightObjects:
                    PlayStep(new HighlightObject(), stepItem);
                    break;
                case Function.GrableObject:
                    PlayStep(new GrableObject(), stepItem);
                    break;
                case Function.ActivateAndHighlight:
                    PlayStep(new ActivateAndHighlight(), stepItem);
                    break;
                case Function.DeactivateAndHighlight:
                    PlayStep(new DeactivateAndHighlight(), stepItem);
                    break;
                default:
                    Debug.Log("");
                    break;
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

        public void PlayStep(IStep step, StepItem stepItem, List<InteractableClass> interactables = null)
        {
            if (stepItem.delayAfterStart != 0 || stepItem.delayBeforeStart != 0)
            {
                PlayStepAsync(step, stepItem, interactables);
            }

            step.StartStep(stepItem, interactables);
        }

        async public void PlayStepAsync(IStep step, StepItem stepItem, List<InteractableClass> interactables = null)
        {
            await Task.Delay(TimeSpan.FromSeconds(stepItem.delayBeforeStart));

            step.StartStep(stepItem, interactables);

            await Task.Delay(TimeSpan.FromSeconds(stepItem.delayAfterStart));

            StartFunction(_stepsData.GetStepItem(stepItem.nextSteps[0])); /////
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
            var items = _stepsData.GetStepItem(_currentStepID).functionStep.itemsForActivate;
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
        StartPosition =0,
        LaserToolRh, //right hand
        LaserToolLh,
        TeleportMarkerDoor01,
        Door01HandleOutside,
        LeverTurnSignal,
        Door01HandleInside,
        TeleportMarkerLB, //Left Back
        MenuButton,
        ReportUI,
        CheckmarkHeadLight,
        Item00,
        Item01,
        Item12,
        Item13,
        Item14,
        Item15
    }
}
