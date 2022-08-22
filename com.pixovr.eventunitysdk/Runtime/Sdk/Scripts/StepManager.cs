using System.Collections.Generic;
using System.Threading.Tasks;
using PixoVR.Core;
using UnityEngine;

namespace PicoVR.Event
{
    public class StepManager : MonoBehaviour
    {
        [SerializeField] private StepsData stepsData;
        [SerializeField] private VoiceOverData voiceOverData;
        private StepItem stepItemData;
        private string currentStepID;
        private string idVoiceOverWrongAction;


        private Dictionary<ItemsEnum, GameObject> dictionaryOfItems;// = new Dictionary<ItemsEnum, GameObject>();
        
        private List<ItemsEnum> listOfTrigeredItems;// = new List<ItemsEnum>();

        
        private void OnEnable()
        {
            dictionaryOfItems.Clear();
            EventBetter.Listen(this, (ItemInformation msg) => RegisterItems(msg.item, msg.GameObject));
            EventBetter.Listen(this, (ClickItemEvent msg) => RegisterClickOnItems(msg.item));

            stepItemData = stepsData.GetStepItem();
            currentStepID = stepItemData.stepID;
            idVoiceOverWrongAction = stepItemData.voiceOverIDWrongAction;
        }

        private void Start()
        {
            StartScenario();
        }

        public GameObject GetGameObjectByID(ItemsEnum itemId)
        {
            return dictionaryOfItems.GetValueOrDefault(itemId);
        }

        private void StartScenario()
        {
            StartFunction(stepsData.GetStepItem());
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
            
            currentStepID = stepItemData.stepID;
            idVoiceOverWrongAction = stepItemData.voiceOverIDWrongAction;
            
            List<GameObject> listGameObjects = new List<GameObject>();
            foreach (var item in stepItem.functionStep.itemsForActivate)
            {
                listGameObjects.Add(dictionaryOfItems[item]);
            }

            if (stepItem.waitForUserAction)
            {
                for (int i = 0; i < stepItem.nextSteps.Count ; i++)
                {
                    EventBetter.Listen(this, (ItemInformation msg) 
                        => StartFunction(stepsData.GetStepItem(stepItem.nextSteps[i])));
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
                default:
                    Debug.Log("");
                    break;
            }
        }

        public void PlayStep(IStep step, StepItem stepItem, List<GameObject> gameObjects = null)
        {
            step.StartStep(stepItem, gameObjects);
            // StartStep(stepItem, (int)stepItem.delayBeforeStart*1000,gameObjects);
        }
        
        async public void PlayStepAsync(IStep step, StepItem stepItem, List<GameObject> gameObjects = null)
        {
            // StartStep(stepItem, (int)stepItem.delayBeforeStart*1000,gameObjects);
            await Task.Delay((int)stepItem.delayBeforeStart*1000);
            
            step.StartStep(stepItem, gameObjects);

            await Task.Delay((int)stepItem.delayAfterStart * 1000);

            StartFunction(stepsData.GetStepItem(stepItem.nextSteps[0])); /////
        }


        public void RegisterItems(ItemsEnum item, GameObject gameObject)
        {
            Debug.Log("Registered item : " + item.ToString() );
            dictionaryOfItems.Add(item, gameObject);
        }

        public void RegisterClickOnItems(ItemsEnum item)
        {
            Debug.Log("RegisterClickOnItems  item : " + item.ToString() );
            listOfTrigeredItems.Add(item);
        }

        public Dictionary<ItemsEnum, GameObject> ReturnItemsDictionary(ItemsEnum item, GameObject gameObject)
        {
            return new Dictionary<ItemsEnum, GameObject>();
        }

        public GameObject GetGameObjectByItemID(ItemsEnum itemID)
        {
            return dictionaryOfItems[itemID];
        }
    }

    [System.Serializable]
    public enum ItemsEnum
    {
        LaserTool_RH = 0,//right hand
        LaserTool_LH, 
        TeleportMarcker_Door_01,
        Door_01,
        Lever_TurnSignal,
        Door_01_Handle_Inside,
        TeleportMarcker_LB, //Left Back
        Menu_Button,
        Report_UI,
        Checkmark_HeadLight ,
        Item00,
        Item01,
        Item12,
        Item13,
        Item14,
        Item15
    }
}

