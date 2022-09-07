using System;
using System.Collections.Generic;
using System.Linq;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.Serialization;

namespace PicoVR.Event
{
    [CreateAssetMenu(menuName = "Scenarios Data Menu/ScenariosData", fileName = "ScenariosData", order = 1)]
    public class ScenariosData : ScriptableObject
    {
        public List<Scenarios> ListOfScenarios;
        
        public StepsData GetDataByID(string id)
        {
            return (from item in ListOfScenarios where item.NameOfScenario.Equals(id) select item.StepsDataLink).FirstOrDefault();
        }
    }

    [Serializable]
    public struct Scenarios
    {
        public string NameOfScenario;
        public StepsData StepsDataLink;
    }
}