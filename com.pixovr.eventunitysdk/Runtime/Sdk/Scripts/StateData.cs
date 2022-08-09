// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
//
// namespace PicoVR.Event
// {
//     [CreateAssetMenu(fileName = "StateData", menuName = "CreateStateData", order = 3)]
//     public class StateData : ScriptableObject
//     {
//         public List<StateItem> ListOfStates;
//     }
//
//
//     [System.Serializable]
//     public class StateItem
//     {
//         public string StepID;
//
//         public StepType TypeOfStep;
//         public List<FunctionsAndParams> Function;
//         
//         // public bool DisableOtherOnThisLevel = false;
//         public List<string> ItemsForDisable;
//         public List<SoundParams> ListOfSound;
//         // public bool PlayMusic = false;
//         public List<string> ItemsForOutline;
//         public bool NeedOpenTheDoor = false;
//         public string PositionForSetAfterFinish;
//         public List<QuizParam> QuizParams;
//         public List<string> StepsCanBeNext;
//         
//         // public bool NeedMusicOnFinished = false;
//         // [DrawIf("NeedMusicOnFinished", true)]
//         // public GameObject Scenario;
//     }
//     
//     [System.Serializable]
//     public enum StepType
//     {
//         Tapping = 0,
//         Lever,
//         Viewing,
//         Quiz,
//         Rotate
//     }
//     
//     [System.Serializable]
//     public enum SoundActionType
//     {
//         Start = 0,
//         Description,
//         WrongAction,
//         Finish
//     }
//     
//     [System.Serializable]
//     public struct SoundParams
//     {
//         public SoundActionType SoundActionType;
//         public bool IsRepeatable;
//         public string SoundId;
//     }
//     
//     [System.Serializable]
//     public struct QuizParam
//     {
//         public string StepTitle;
//         public string StepDescripton;
//         public List<string> Buttons;//first button - true answer
//     }
//
//     [System.Serializable]
//     public enum Functions
//     {
//         HideObjects =0,
//         ShowObjects,
//         PlaySound,
//         HighlightObjects,
//         OutlineObjects
//     }
//
//
//     [System.Serializable]
//     public struct FunctionsAndParams
//     {
//         public Functions Function;
//         public List<string> Items;
//         public List<string> Objects;
//     }
// }
