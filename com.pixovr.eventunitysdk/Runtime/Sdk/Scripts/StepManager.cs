using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using PixoVR.Apex;
using PixoVR.Apex.XAPI;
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

            ApexSystem.Instance.OnJoinSessionSuccess.AddListener(OnJoinSessionSuccess);
            ApexSystem.Instance.OnJoinSessionFailed.AddListener(OnJoinSessionFailed);

            if (StatesService.ApexSessionState.IsLoggedIn)
            {
                var contextExtension = new Extension();
                contextExtension.AddSimple("Session Start Time", $"{DateTime.UtcNow}");
                contextExtension.AddSimple("UserName", $"{StatesService.ApexSessionState.UserName}");
                contextExtension.AddSimple("Mode", $"{StatesService.CurrentScenario}");

                StatesService.ApexSessionState.StartTime = DateTime.UtcNow;

                ApexSystem.JoinSession($"{StatesService.CurrentScenario}", contextExtension);
            }
        }

        private void OnJoinSessionFailed(FailureResponse failureResponse)
        {
            Debug.Log("Apex OnJoinSessionFailed");
        }

        private void OnJoinSessionSuccess(HttpResponseMessage httpResponseMessage)
        {
            Debug.Log("Apex OnJoinSessionSuccess");
        }

        private void OnEnable()
        {
            if (StatesService.StepsData != null)
            {
                _stepsData = StatesService.StepsData;
            }
        }

        private void Start()
        {
            StartCoroutine(PreparingForStart());
        }

        IEnumerator PreparingForStart()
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
            StartStep_Function(_stepsData.GetStepItem());
        }

        private void StartStep_Function(StepItem stepItem) //StartStep
        {
            StartCoroutine(StartStep_FunctionEnumerator(stepItem)); //StartStepEnumerator
        }

        IEnumerator StartStep_FunctionEnumerator(StepItem stepItem)
        {
            yield return new WaitForSeconds(0.5f);

            if (stepItem.waitForUserAction)
            {
                EventBetter.Unlisten<TriggeredItemEvent>(this);
            }

            _audioService.StopRepeatable();

            _currentStepID = stepItem.stepID;
            isWaitForUserChoice = false;
            _isLastFunctionInStep = false;

            _currentFunctionID = 0;
            StartFunction(stepItem);
        }


        private void StartFunction(StepItem stepItem)
        {
            StepFunction stepFunction = stepItem.functionsStep[_currentFunctionID];
            _isLastFunctionInStep = (stepItem.functionsStep.Count - _currentFunctionID) == 1;
            isWaitForUserChoice = false;

            switch (stepFunction.function)
            {
                case Function.ActivateObject:
                    Debug.Log("case Function.ActivateObject");
                    ExecuteFunction(new ActivateObject(), stepItem, stepFunction);
                    break;
                case Function.DeactivateObject:
                    Debug.Log("case Function.DeactivateObject");
                    ExecuteFunction(new DeactivateObject(), stepItem, stepFunction);
                    break;
                case Function.HighlightObjects:
                    Debug.Log("case Function.HighlightObjects");
                    ExecuteFunction(new HighlightObject(), stepItem, stepFunction);
                    break;
                case Function.TurnOffHighlightObject:
                    Debug.Log("case Function.TurnOffHighlightObject");
                    ExecuteFunction(new TurnOffHighlightObject(), stepItem, stepFunction);
                    break;
                case Function.ActivateAndHighlight:
                    Debug.Log("case Function.ActivateAndHighlight");
                    ExecuteFunction(new ActivateAndHighlight(), stepItem, stepFunction);
                    break;
                case Function.DeactivateAndHighlightOff:
                    Debug.Log("case Function.DeactivateAndHighlightOff");
                    ExecuteFunction(new DeactivateAndHighlightOff(), stepItem, stepFunction);
                    break;
                case Function.PlayVoiceOver:
                    Debug.Log("case Function.PlayVoiceOver");
                    ExecuteFunction(new PlayVoiceOver(), stepItem, stepFunction);
                    break;
                case Function.OpenTheDoor:
                    Debug.Log("case Function.OpenTheDoor");
                    ExecuteFunction(new OpenTheDoor(), stepItem, stepFunction);
                    break;
                case Function.GrableOrInteractObject:
                    Debug.Log("case Function.GrableOrInteractObject");
                    ExecuteFunction(new GrableOrInteractObject(), stepItem, stepFunction);
                    break;
                case Function.TeleportToPosition:
                    Debug.Log("case Function.TeleportToPosition");
                    ExecuteFunction(new TeleportToPosition(), stepItem, stepFunction);
                    break;
                case Function.TransitToScene:
                    Debug.Log("case Function.TransitToScene");
                    ExecuteFunction(new TransitToScene(), stepItem, stepFunction);
                    break;
                case Function.StartPlayAnimation:
                    Debug.Log("case Function:StartPlayAnimation");
                    ExecuteFunction(new StartPlayAnimation(), stepItem, stepFunction);
                    break;
                case Function.StartReverseAnimation:
                    Debug.Log("case Function:StartReverseAnimation");
                    ExecuteFunction(new StartReverseAnimation(), stepItem, stepFunction);
                    break;
                case Function.OpenInspectionMenuForItem:
                    Debug.Log("case Function:OpenInspectionMenuForItem");
                    ExecuteFunction(new OpenInspectionMenuForItem(), stepItem, stepFunction);
                    break;
                case Function.PrepareInspectionReport:
                    Debug.Log("case Function:PrepareInspectionReport");
                    ExecuteFunction(new PrepareInspectionReport(), stepItem, stepFunction);
                    break;
                case Function.OpenInformationMenuAboutItem:
                    Debug.Log("case Function:OpenInformationMenuAboutItem");
                    ExecuteFunction(new OpenInformationMenuAboutItem(), stepItem, stepFunction);
                    break;
                case Function.GenerateBreakdown:
                    Debug.Log("case Function:GenerateBreakdown");
                    ExecuteFunction(new GenerateBreakdown(), stepItem, stepFunction);
                    break;
                case Function.SetDefaultState:
                    Debug.Log("case Function:SetDefaultStateForItem");
                    ExecuteFunction(new SetDefaultStateForItem(), stepItem, stepFunction);
                    break;
                case Function.TurnOnObjects:
                    Debug.Log("case Function.ActivateObject");
                    ExecuteFunction(new TurnOnObjects(), stepItem, stepFunction);
                    break;
                case Function.TurnOffObjects:
                    Debug.Log("case Function.DeactivateObject");
                    ExecuteFunction(new TurnOffObjects(), stepItem, stepFunction);
                    break;
                case Function.WaitingForChoice:
                    Debug.Log("case Function.WaitingForChoice");
                    isWaitForUserChoice = true;
                    ExecuteFunction(new TurnOffObjects(), stepItem, stepFunction);
                    // ExecutePreparingFunction(new WaitingForChoice(), stepItem, stepFunction);
                    break;
                case Function.HighlightOnSelection:
                    Debug.Log("case Function.HighlightOnSelection");
                    ExecuteFunction(new HighlightOnSelection(), stepItem, stepFunction);
                    break;
                default:
                    break;
            }
        }

        private void ExecuteFunction(IStep step, StepItem stepItem, StepFunction function)
        {
            List<InteractableClass> listGameObjects = new List<InteractableClass>();

            bool isWaitForDone = function.waitForDone;

            foreach (var item in function.itemsForAction)
            {
                listGameObjects.Add(dictionaryOfItems[item]);
            }

            EventBetter.Unlisten<TriggeredItemEvent>(this);

            if (isWaitForUserChoice)
            {
                EventBetter.Listen(this, (TriggeredItemEvent msg) => RegisterTriggeredItems(msg.item));
            }

            else if (isWaitForDone && !_isLastFunctionInStep)
            {
                step.OnFunctionFinished += () =>
                {
                    _currentFunctionID += 1;
                    StartFunction(stepItem);
                };
            }

            else if (stepItem.waitForUserAction && stepItem.nextSteps.Count != 0)
            {
                EventBetter.Listen(this, (TriggeredItemEvent msg) => RegisterTriggeredItems(msg.item));
            }

            step.StartStep(stepItem, function, listGameObjects, () => 
            {
                isWaitForDone = false; 
            });

            if (_isLastFunctionInStep && stepItem.nextSteps.Count != 0 && !isWaitForUserChoice)
            {
                if (isWaitForDone && !stepItem.waitForUserAction)
                {
                    step.OnFunctionFinished += () =>
                    {
                        StartStep_Function(_stepsData.GetStepItem(stepItem.nextSteps[0]));
                    };
                }

                else if (!stepItem.waitForUserAction)
                {
                    StartStep_Function(_stepsData.GetStepItem(stepItem.nextSteps[0]));
                }
            }

            else if (!_isLastFunctionInStep && !isWaitForDone && !isWaitForUserChoice)
            {
                _currentFunctionID += 1;
                StartFunction(stepItem);
            }
        }

        private void RegisterItems(ItemsEnum item, InteractableClass interactableClass)
        {
            Debug.Log("Registered item : X" + (int)item + "  " + item.ToString(), interactableClass.gameObject);

            dictionaryOfItems.Add(item, interactableClass);
        }

        private void RegisterTriggeredItems(ItemsEnum item)
        {
            Debug.Log("RegisterClickOnItems  item : " + item.ToString());

            var stepItem = _stepsData.GetStepItem(_currentStepID);
            var function = stepItem.functionsStep.Last();
            var items = function.itemsForAction;
            var isItemCorrect = items.Any(s => s == item);
            listOfTrigeredItems.Add(item);

            if (!isWaitForUserChoice)
            {
                if (isItemCorrect)
                {
                    var stepId = stepItem.nextSteps[items.IndexOf(item)];
                    var nextStep = _stepsData.GetStepItem(stepId);
                    StartStep_Function(nextStep);
                }
                else
                {
                    if (stepItem.voiceOverIDWrongAction != string.Empty)
                    {
                        // _audioService.PlayVoice(stepItem.voiceOverIDWrongAction);
                        PlayVoiceOver(stepItem.voiceOverIDWrongAction);
                    }
                }
            }
            else
            {
                var presentedItem = items.SingleOrDefault(x => x == listOfTrigeredItems.Last());
                bool isChoiceGood = false;

                if (presentedItem != null)
                {
                    if (items[0] == listOfTrigeredItems.Last() && listOfTrigeredItems.Count >= 2)
                    {
                        for (int i = 1; i < items.Count; i++)
                        {
                            if (items[i] == listOfTrigeredItems[^2])
                            {
                                isChoiceGood = true;
                                var stepId = stepItem.nextSteps[i - 1];
                                var nextStep = _stepsData.GetStepItem(stepId);
                                StartStep_Function(nextStep);
                            }
                        }
                    }
                }

                if (!isChoiceGood && items[0] == listOfTrigeredItems.Last())
                {
                    if (stepItem.voiceOverIDWrongAction != string.Empty)
                    {
                        // _audioService.PlayVoice(stepItem.voiceOverIDWrongAction);
                        PlayVoiceOver(stepItem.voiceOverIDWrongAction);
                    }
                }
                else if (!isChoiceGood && presentedItem != null && function.voiceOver != String.Empty)
                {
                    var voiceOvers = function.voiceOver.Split(new char[] { '#' });

                    if (voiceOvers.Length < items.Count)
                    {
                        Debug.Log("You don't have enough parameters, the first one will be used for all!");
                    }

                    for (int i = 0; i < items.Count; i++)
                    {
                        if (items[i] == listOfTrigeredItems.Last())
                        {
                            PlayVoiceOver(voiceOvers[i]);
                            // _audioService.PlayVoice(voiceOvers[i]);
                        }
                    }
                }
            }
        }

        private void PlayVoiceOver(string idVo)
        {
            var voiceOverData = _audioService.GetOverOverData(idVo);

            if (!StatesService.GuideModeState.IsModeActive)
            {
                if (voiceOverData.isGuided)
                {
                    _audioService.UpdateLastRepeatable(idVo);
                }
                else
                {
                    _audioService.PlayRepeatable(idVo);
                }
            }

            else
            {
                EventBetter.Raise(new GuideVoiceOverPlayEvent()
                {
                    VoiceOverName = idVo
                });
                
                _audioService.PlayRepeatable(idVo);
            }
        }
        
        [ContextMenu("CheckAvailabilityItemsFromScenario")]
        public void CheckAvailability()
        {
            foreach (var step in _stepsData.listOfSteps)
            {
                foreach (var function in step.functionsStep)
                {
                    foreach (var item in function.itemsForAction)
                    {
                        if (!dictionaryOfItems.ContainsKey(item))
                        {
                            Debug.Log("Item: " + (int)item + "    " + item.ToString() + " - not registered!");
                        }
                    }
                }
            }
        }
    }

    [System.Serializable]
    public enum ItemsEnum
    {
        None = -1,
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
        BulbLampTowardsHighBeamLeft = 51,
        BulbLampTowardsHighBeamRight = 52,

        // ----- //
        LeftTurnSignalIndicator = 8,
        LeftTurnSignalLampFront = 9,
        BulbLeftTurnSignalLampFront = 47,
        LeftTurnSignalTruckLampBack = 10, //Truck
        BulbLeftTurnSignalTruckLampBack = 49,
        LeftTurnSignalTrailerLampBack = 74, //Trailer
        BulbLeftTurnSignalTrailerLampBack = 61,

        // ----- //
        RightTurnSignalIndicator = 11,
        RightTurnSignalLampFront = 12,
        BulbRightTurnSignalLampFront = 48,
        RightTurnSignalTruckLampBack = 13, //Truck
        BulbRightTurnSignalTruckLampBack = 50,
        RightTurnSignalTrailerLampBack = 73, //Trailer
        BulbRightTurnSignalTrailerLampBack = 62,

        // --- //
        BrakeHandle = 19,
        BrakeHandleOn = 38,
        BrakeHandleOff = 39,
        BrakeHandleInndicator = 77,
        BrakeTruckLightLeft = 20,
        BulbBrakeTruckLightLeft = 55,
        BrakeTruckLightRight = 21,
        BulbBrakeTruckLightRight = 56,
        BrakeLightTrailerLeft = 75,
        BrakeLightTrailerRight = 76,
        BulbBrakeLightTrailerLeft = 63,
        BulbBrakeLightTrailerRight = 64,
        BrakePanel = 40,

        // --- //
        FrontLightLeft = 79,
        FrontLightRight = 80,
        SideLightLeft = 17,
        SideLightRight = 18,
        TrailerSideLightLeft = 53,
        TrailerSideLightRight = 54,

        // -- --
        ScoreUI = 22,
        ScoringPass = 81,
        ScoringFail = 82,
        ScoringNotFull = 83,
        CheckmarkHeadLight = 24,
        ReportUI = 23,
        InspectionUI = 44,
        TransitToScene_01 = 25,
        TransitToScene_02 = 27,
        TransitToScene_03 = 28,
        Nothing = 35,
        UserSatDown = 45,
        UserGotUp = 46,
        AnimationLeftTurnSignalLampFront = 65,
        AnimationRightTurnSignalLampFront = 66,
        AnimationLeftTurnSignalTruckLampBack = 67,
        AnimationRightTurnSignalTruckLampBack = 68,
        AnimationLeftTurnSignalTrailerLampBack = 69,
        AnimationRightTurnSignalTrailerLampBack = 70,
        AngleHighBeamLampLeft = 71,
        AngleHighBeamLampRight = 72,
        RightAnswer = 57,
        WrongAnswer = 58,
        LaserToolRh = 1, //right hand
        LaserToolLh = 2,
        DoorOpened = 36,
        UIHideIndicators = 34,
        WORKER_LEFT = 78,
        WORKER_RIGHT = 85,
        GameMenu = 84,
        TeleportMarkerNearGameMenu = 86,
        ALREADY_INSPECTED = 87,
        ItemLAST = 88
    }
}