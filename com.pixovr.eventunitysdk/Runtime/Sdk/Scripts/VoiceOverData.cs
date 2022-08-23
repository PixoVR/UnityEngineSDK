using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PicoVR.Event
{
    [CreateAssetMenu(fileName = "VoiceOverData", menuName = "CreateVoiceOverData", order = 4)]
    public class VoiceOverData : ScriptableObject
    {
        
        [SerializeField] private List<VoiceOverInfo> _voiceOverInfos;


        public AudioClip GetVoiceOverByID(string voID)
        {
            return (from item in _voiceOverInfos where item.id.Equals(voID) select item.voiceOver).FirstOrDefault();
        }
        

        [System.Serializable]
       public struct VoiceOverInfo
        {
            [SerializeField] public string id;
            [SerializeField] public AudioClip voiceOver;
        }
        
        
    }
}
