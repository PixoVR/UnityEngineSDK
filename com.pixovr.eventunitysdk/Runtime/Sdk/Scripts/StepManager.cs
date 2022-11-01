using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using PixoVR.Event;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public class StepManager : MonoBehaviour
    {
        public static bool isListen = false;
        [SerializeField] private StepsData _stepsData;
        [SerializeField] private string _currentStepID;
        [SerializeField] private int _currentFunctionID;
        
        private bool _isLastFunctionInStep;
        private bool isWaitForUserChoice;

        private readonly Dictionary<ItemsEnum, InteractableClass> dictionaryOfItems =
            new Dictionary<ItemsEnum, InteractableClass>();

        private readonly List<ItemsEnum> listOfTrigeredItems = new List<ItemsEnum>();

        private AudioService _audioService;
        
        private VoiceOverData _voData;
        
        private void Awake()
        {
            EventBetter.Listen(this, (ItemInformation msg) => RegisterItems(msg.Item, msg.InteractableClass));

            isListen = true;
            _isLastFunctionInStep = false;
            EventBetter.Raise(new WaitStepManager()
            {
                IsStart = true,
            });
        }

        private void OnEnable()
        {
            if (StatesService.StepsData != null)
            {
                _stepsData = StatesService.StepsData;
            }
        }

        IEnumerator Start()
        {
            yield return new WaitForSeconds(1);
            _audioService = ServiceLocator.Resolve<AudioService>();
            if (StatesService.VoiceOverData != null)
            {
                _audioService.InitCurrentVoiceOverdata(StatesService.VoiceOverData);
            }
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
            StartCoroutine(StartFunctionEnumerator(stepItem));
            
            // if (stepItem.waitForUserAction)
            // {
            //     for (int i = 0; i < stepItem.nextSteps.Count; i++)
            //     {
            //         EventBetter.Unlisten<TriggeredItemEvent>(this);
            //     }   
            // }
            //
            // ServiceLocator.Resolve<AudioService>().StopRepeatable();
            //
            // _currentStepID = stepItem.stepID;
            // isWaitForUserChoice = false;
            // _isLastFunctionInStep = false;
            //
            // ExecuteFunction(stepItem, 0);
            //
            // if (stepItem.waitForUserAction)
            // {
            //     if (isWaitForUserChoice)
            //     {
            //         EventBetter.Listen(this,
            //             (TriggeredItemEvent msg) => SelectByUserAnswer(msg.item, msg.variantState));
            //     }
            //     else
            //     {
            //         EventBetter.Listen(this, (TriggeredItemEvent msg) => RegisterTriggeredItems(msg.item));
            //     }
            // }
        }
        
        IEnumerator StartFunctionEnumerator(StepItem stepItem)
        {
            yield return new WaitForSeconds(0.5f);

            if (stepItem.waitForUserAction)
            {
                for (int i = 0; i < stepItem.nextSteps.Count; i++)
                {
                    EventBetter.Unlisten<TriggeredItemEvent>(this);
                }
            }

            _audioService.StopRepeatable();
            //ServiceLocator.Resolve<AudioService>().StopRepeatable();

            _currentStepID = stepItem.stepID;
            isWaitForUserChoice = false;
            _isLastFunctionInStep = false;

            ExecuteFunction(stepItem, 0);

            if (stepItem.waitForUserAction)
            {
                if (isWaitForUserChoice)
                {
                    EventBetter.Listen(this,
                        (TriggeredItemEvent msg) => SelectByUserAnswer(msg.item, msg.variantState));
                }
                else
                {
                    EventBetter.Listen(this, (TriggeredItemEvent msg) => RegisterTriggeredItems(msg.item));
                }
            }
        }


        private void ExecuteFunction(StepItem stepItem, int numOfFunction)
        {
            _currentFunctionID = numOfFunction;
            StepFunction stepFunction = stepItem.functionsStep[numOfFunction];
            _isLastFunctionInStep = (stepItem.functionsStep.Count - numOfFunction) == 1;
            isWaitForUserChoice = false;

            switch (stepFunction.function)
            {
                case Function.ActivateObject:
                    Debug.Log("case Function.ActivateObject");
                    PlayStep(new ActivateObject(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.DeactivateObject:
                    Debug.Log("case Function.DeactivateObject");
                    PlayStep(new DeactivateObject(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.HighlightObjects:
                    Debug.Log("case Function.HighlightObjects");
                    PlayStep(new HighlightObject(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.TurnOffHighlightObject:
                    Debug.Log("case Function.TurnOffHighlightObject");
                    PlayStep(new TurnOffHighlightObject(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.ActivateAndHighlight:
                    Debug.Log("case Function.ActivateAndHighlight");
                    PlayStep(new ActivateAndHighlight(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.DeactivateAndHighlightOff:
                    Debug.Log("case Function.DeactivateAndHighlightOff");
                    PlayStep(new DeactivateAndHighlightOff(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.PlayVoiceOver:
                    Debug.Log("case Function.PlayVoiceOver");
                    PlayStep(new PlayVoiceOver(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.OpenTheDoor:
                    Debug.Log("case Function.OpenTheDoor");
                    PlayStep(new OpenTheDoor(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.GrableOrInteractObject:
                    Debug.Log("case Function.GrableOrInteractObject");
                    PlayStep(new GrableOrInteractObject(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.TeleportToPosition:
                    Debug.Log("case Function.TeleportToPosition");
                    PlayStep(new TeleportToPosition(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.TransitToScene:
                    Debug.Log("case Function.TransitToScene");
                    PlayStep(new TransitToScene(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.StartPlayAnimation:
                    Debug.Log("case Function:StartPlayAnimation");
                    PlayStep(new StartPlayAnimation(), stepItem, stepFunction, numOfFunction);
                    break;                
                case Function.StartReverseAnimation:
                    Debug.Log("case Function:StartReverseAnimation");
                    PlayStep(new StartReverseAnimation(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.OpenInspectionMenuForItem:
                    Debug.Log("case Function:OpenInspectionMenuForItem");
                    PlayStep(new OpenInspectionMenuForItem(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.PrepareInspectionReport:
                    Debug.Log("case Function:PrepareInspectionReport");
                    PlayStep(new PrepareInspectionReport(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.OpenInformationMenuAboutItem:
                    Debug.Log("case Function:OpenInformationMenuAboutItem");
                    PlayStep(new OpenInformationMenuAboutItem(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.GenerateBreakdown:
                    Debug.Log("case Function:GenerateBreakdown");
                    PlayStep(new GenerateBreakdown(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.SetDefaultState:
                    Debug.Log("case Function:SetDefaultStateForItem");
                    PlayStep(new SetDefaultStateForItem(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.TurnOnObjects:
                    Debug.Log("case Function.ActivateObject");
                    PlayStep(new TurnOnObjects(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.TurnOffObjects:
                    Debug.Log("case Function.DeactivateObject");
                    PlayStep(new TurnOffObjects(), stepItem, stepFunction, numOfFunction);
                    break;
                case Function.WaitingForChoice:
                    Debug.Log("case Function.WaitingForChoice");
                    isWaitForUserChoice = true;
                    PlayStep(new WaitingForChoice(), stepItem, stepFunction, numOfFunction);
                    break;
                default:
                    Debug.Log("");
                    break;
            }
        }

        private void PlayStep(IStep step, StepItem stepItem, StepFunction function, int numOfFunction)
        {
            List<InteractableClass> listGameObjects = new List<InteractableClass>();
            
            foreach (var item in function.itemsForAction)
            {
                listGameObjects.Add(dictionaryOfItems[item]);
            }
            

            step.StartStep(stepItem, function, listGameObjects);
            
            if (_isLastFunctionInStep)
            {
                if (!stepItem.waitForUserAction)
                {
                    if (stepItem.nextSteps.Count != 0)
                    {
                        if (function.waitForDone)
                        {
                            step.OnStepFinished += () => { StartFunction(_stepsData.GetStepItem(stepItem.nextSteps[0])); };
                        }
                        else
                        {
                            StartFunction(_stepsData.GetStepItem(stepItem.nextSteps[0]));
                        }

                    }
                }
            }
            else 
            {
                if (function.waitForDone)
                {
                    step.OnStepFinished += () => { ExecuteFunction(stepItem, numOfFunction + 1); };
                    // EventBetter.Listen(this,
                    //     (FunctionStatus msg) => ExecuteFunction(stepItem, numOfFunction + 1));
                }
                else
                { 
                    ExecuteFunction(stepItem, numOfFunction + 1);
                }
            }
        }

        private void RegisterItems(ItemsEnum item, InteractableClass interactableClass)
        {
            Debug.Log("Registered item : X"+(int)item+"  " + item.ToString(), interactableClass.gameObject);
            
            dictionaryOfItems.Add(item, interactableClass);
        }

        private void RegisterTriggeredItems(ItemsEnum item)
        {
            Debug.Log("RegisterClickOnItems  item : " + item.ToString());
            
            var stepItem = _stepsData.GetStepItem(_currentStepID);
            var items = stepItem.functionsStep.Last().itemsForAction;
            var isItemCorrect = items.Any(s => s == item);

            if (isItemCorrect)
            {
                StartFunction(_stepsData.GetStepItem(stepItem.nextSteps[items.IndexOf(item)]));
            }
            else
            {
                if (stepItem.voiceOverIDWrongAction != string.Empty)
                {
                    _audioService.PlayVoice(stepItem.voiceOverIDWrongAction);
                }
            }

            listOfTrigeredItems.Add(item);
        }

        private void SelectByUserAnswer(ItemsEnum item, int variantState)
        {
            var stepItem = _stepsData.GetStepItem(_currentStepID);
            var items = stepItem.functionsStep.Last().itemsForAction.First();
            StartFunction(_stepsData.GetStepItem(stepItem.nextSteps[variantState]));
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
        
        [ContextMenu("CheckAvailabilityItemsFromScenario")]
        public  void CheckAvailability()
        {
            foreach (var step in _stepsData.listOfSteps)
            {
                foreach (var function in step.functionsStep)
                {
                    foreach (var item in function.itemsForAction)
                    {
                        if (!dictionaryOfItems.ContainsKey(item))
                        {
                            Debug.Log("Item: " +(int)item+ "    "+ item.ToString() + " - not registered!");
                        }
                    }
                }
            }
        }
    }

    [System.Serializable]
    public enum ItemsEnum
    {
        None =-1,
        StartPosition = 0,
        TeleportMarkerDoor01 = 3,
        DoorCabin = 29,
        Door01HandleOutside = 4,
        Door01HandleInside = 6,
        //---//
        LeverTurnSignal = 5,
        LeverTurnSignalDOWN = 31,
        LeverTurnSignalUP = 32,
        LeverTurnSignalTOWARDS = 33,
        //---//
        TeleportInsideCabine = 26,
        TeleportMarkerTruckLB = 7, //Left Back
        TeleportMarkerTruckLF = 41, //Left Forward
        TeleportMarkerTruckRB = 42, //Right Back
        TeleportMarkerTruckRF = 43, //Right Forward
        TeleportMarkerTrailerLB = 59, //Trailer Left Back
        TeleportMarkerTrailerRB = 60, //Trailer Right Back
        //----//
        RightHighBeamIndicator = 14,
        LampTowardsHighBeamLeft = 15,
        LampTowardsHighBeamRight = 16,
        BulbLampTowardsHighBeamLeft =  51,
        BulbLampTowardsHighBeamRight =  52,
        // ----- //
        LeftTurnSignalIndicator = 8,
        LeftTurnSignalLampFront = 9,
        BulbLeftTurnSignalLampFront =  47,
        LeftTurnSignalTruckLampBack = 10, //Truck
        BulbLeftTurnSignalTruckLampBack =  49,
        LeftTurnSignalTrailerLampBack = 74, //Trailer
        BulbLeftTurnSignalTrailerLampBack =  61,
        // ----- //
        RightTurnSignalIndicator = 11,
        RightTurnSignalLampFront = 12,
        BulbRightTurnSignalLampFront =  48,        
        RightTurnSignalTruckLampBack = 13, //Truck
        BulbRightTurnSignalTruckLampBack =  50,
        RightTurnSignalTrailerLampBack = 73, //Trailer
        BulbRightTurnSignalTrailerLampBack =  62,
        // --- //
        BrakeHandle = 19,
        BrakeHandleOn = 38,
        BrakeHandleOff = 39,
        BrakeHandleInndicator = 77,
        BrakeTruckLightLeft = 20,
        BulbBrakeTruckLightLeft =  55,
        BrakeTruckLightRight = 21,
        BulbBrakeTruckLightRight =  56,
        BrakeLightTrailerLeft = 75,
        BrakeLightTrailerRight = 76,
        BulbBrakeLightTrailerLeft =  63,
        BulbBrakeLightTrailerRight =  64,
        BrakePanel = 40,
        // --- //
        SideLightLeft = 17,
        SideLightRight = 18,
        BulbSideLightLeft =  53,
        BulbSideLightRight =  54,
        // -- --
        ScoreUI = 22,
        CheckmarkHeadLight = 24,
        ReportUI = 23,
        InspectionUI = 44,
        TransitToScene_01 = 25,
        TransitToScene_02 = 27,
        TransitToScene_03 = 28,
        Nothing = 35,
        UserSatDown = 45,
        UserGotUp = 46,
        AnimationLeftTurnSignalLampFront =  65,
        AnimationRightTurnSignalLampFront =  66,
        AnimationLeftTurnSignalTruckLampBack =  67,
        AnimationRightTurnSignalTruckLampBack =  68,
        AnimationLeftTurnSignalTrailerLampBack =  69,
        AnimationRightTurnSignalTrailerLampBack =  70,
        AngleHighBeamLampLeft = 71,
        AngleHighBeamLampRight = 72,
        RightAnswer =  57,
        WrongAnswer =  58,
        LaserToolRh = 1, //right hand
        LaserToolLh = 2,
        DoorOpened = 36,
        UIHideIndicators = 34,
        // TeleportLB = 37,
        Item16 = 78
    }
}
