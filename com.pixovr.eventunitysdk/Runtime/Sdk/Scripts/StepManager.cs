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
        [SerializeField] private StepsData _stepsData;
        [SerializeField] private VoiceOverData _voiceOverData;
        private StepItem _stepItemData;
        private string _currentStepID;
        private string _idVoiceOverWrongAction;
        private Dictionary<ItemsEnum,InteractableClass > dictionaryOfItems= new Dictionary<ItemsEnum, InteractableClass> ();
        private List<ItemsEnum> listOfTrigeredItems;
        
        private void Awake()
        {
          //  dictionaryOfItems.Clear();
            EventBetter.Listen(this, (ItemInformation msg) => RegisterItems(msg.item, msg.interactableClass));
            EventBetter.Listen(this, (ClickItemEvent msg) => RegisterClickOnItems(msg.item));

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
                for (int i = 0; i < stepItem.nextSteps.Count ; i++)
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

            if (stepItem.waitForUserAction)
            {
                for (int i = 0; i < stepItem.nextSteps.Count ; i++)
                {
                    EventBetter.Listen(this, (ItemInformation msg) 
                        => StartFunction(_stepsData.GetStepItem(stepItem.nextSteps[i])));
                }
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
        }

        public void PlayStep(IStep step, StepItem stepItem, List<InteractableClass> interactables = null)
        {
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
            Debug.Log("Registered item : " + item.ToString() );
            dictionaryOfItems.Add(item, interactableClass);
        }

        public void RegisterClickOnItems(ItemsEnum item)
        {
            Debug.Log("RegisterClickOnItems  item : " + item.ToString() );
            listOfTrigeredItems.Add(item);
        }

        public Dictionary<ItemsEnum, InteractableClass> ReturnItemsDictionary(ItemsEnum item, InteractableClass gameObject)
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
        LaserToolRh = 0,//right hand
        LaserToolLh, 
        TeleportMarkerDoor01,
        Door01HandleOutside,
        LeverTurnSignal,
        Door01HandleInside,
        TeleportMarkerLB, //Left Back
        MenuButton,
        ReportUI,
        CheckmarkHeadLight ,
        Item00,
        Item01,
        Item12,
        Item13,
        Item14,
        Item15
    }
}

