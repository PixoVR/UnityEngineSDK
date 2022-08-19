using System.Collections.Generic;
using System.Linq;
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
            currentStepID = stepItemData.stepID;
            idVoiceOverWrongAction = stepItemData.voiceOverIDWrongAction;
            StartFunction(stepsData.GetStepItem());
        }

        private void StartFunction(StepItem stepItem = null)
        {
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
                
              
                foreach (var item in stepItem.nextSteps)
                {
                    EventBetter.Listen(this, (ItemInformation msg) => RegisterItems(msg.item, msg.GameObject));
                    foreach (var VARIABLE in COLLECTION)
                    {
                        
                    }
                    stepItem.functionStep.itemsForActivate
                    // EventBetter.Listen(this, (ItemInformation msg) => StartFunction(msg.item));
                }
                
            }

            switch (stepItem.functionStep.function)
            {
                case Function.PlayVoiceOver:
                    PlayStep(new PlayVoiceOver(), stepItem);
                    break;
                case Function.ActivateObject:
                    // ActivateObjects(new ActivateObject(), stepFunction);
                    break;
                case Function.HighlightObjects:
                    PlayStep(new HighlightObject(), stepItem);
                    // ActivateObjects(new HighlightObject(), stepFunction);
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
        Item01 = 0,
        Item02,
        Item03,
        Item04,
        Item05,
        Item06,
        Item07,
        Item08,
        Item09,
        Item10,
        Item11,
        Item12,
        Item13,
        Item14,
        Item15,
        Item16,
        Item17,
        Item18,
        Item19,
        Item20,
        Item21,
        Item22,
        Item23,
        Item24,
        Item25,
        Item26,
        Item27,
        Item28,
        Item29,
        Item30,
        Item31,
        Item32,
        Item33,
        Item34,
        Item35,
        Item36,
        Item37,
        Item38,
        Item39,
        Item40,
        Item41,
        Item42,
        Item43,
        Item44,
        Item45,
        Item46,
        Item47,
        Item48,
        Item49,
        Item50,
        Item51,
        Item52,
        Item53,
        Item54,
        Item55,
        Item56,
        Item57,
        Item58,
        Item59,
        Item60,
        Item61,
        Item62,
        Item63,
        Item64,
        Item65,
        Item66,
        Item67,
        Item68,
        Item69,
        Item70
    }
}

