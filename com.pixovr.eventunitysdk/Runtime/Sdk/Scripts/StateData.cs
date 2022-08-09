using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    [CreateAssetMenu(fileName = "StateData", menuName = "CreateStateDataa", order = 3)]
    public class StateData : ScriptableObject
    {
        public string StepID;
        // public bool DisableOtherOnThisLevel = false;
        public List<string> ItemsForDisable;

        public List<SoundParams> ListOfSound;
        // public bool PlayMusic = false;
        public StepType TypeOfStep;
        public List<string> ItemsForOutline;
        public bool NeedOpenTheDoor = false;
        public string PositionForSetAfterFinish;
        public List<QuizParam> QuizParams;
        public List<string> StepsCanBeNext;
        
        

        // public bool NeedMusicOnFinished = false;
        // [DrawIf("NeedMusicOnFinished", true)]
        // public GameObject Scenario;

        
        void Start()
        {
        
        }
        void Update()
        {
        
        }
    }
    
    [System.Serializable]
    public enum StepType
    {
        Tapping = 0,
        Lever,
        Viewing,
        Quiz,
        Rotate
    }
    
    [System.Serializable]
    public enum SoundActionType
    {
        Start = 0,
        Description,
        WrongAction,
        Finish
    }
    
    [System.Serializable]
    public struct SoundParams
    {
        public SoundActionType SoundActionType;
        public bool IsRepeatable;
        public string SoundId;
    }
    
    [System.Serializable]
    public struct QuizParam
    {
        public string StepTitle;
        public string StepDescripton;
        public List<string> Buttons;//first button - true answer
    }

}
