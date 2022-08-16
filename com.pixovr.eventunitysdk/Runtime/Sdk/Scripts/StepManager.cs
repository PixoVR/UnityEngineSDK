using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class StepManager : MonoBehaviour
    {
        [SerializeField] private StepsData stepsData;
        private StepDataInformation stepDataInformation;
        private string currentStepID;
        private string idVoiceOverWrongAction;

        private Dictionary<ItemsEnum, GameObject> dictionaryOfItems = new Dictionary<ItemsEnum, GameObject>();

        // [SerializeField] Dictionary<ItemsEnum, GameObject> dictionaryOfItems = new Dictionary<ItemsEnum, GameObject>();

        // EventBetter.YieldListener<RegisterItem>


        private void OnEnable()
        {
            dictionaryOfItems.Clear();
            stepDataInformation = stepsData.GetStepInformation();
            currentStepID = stepDataInformation.StepID;
            idVoiceOverWrongAction = stepDataInformation.VoiceOverIDWrongAction;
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
            currentStepID = stepDataInformation.StepID;
            idVoiceOverWrongAction = stepDataInformation.VoiceOverIDWrongAction;
            // stepDataInformation.FunctionStep ;
            
        }

        private void StartFunction(FunctionStruct functionStruct)
        {

        }

        public void RegisterItems(ItemsEnum item, GameObject gameObject)
        {
            dictionaryOfItems.Add(item, gameObject);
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
        Item01,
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

