using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    [CreateAssetMenu(fileName = "VoiceOverData", menuName = "CreateVoiceOverData", order = 4)]
    public class VoiceOverData : ScriptableObject
    {
        
        [SerializeField] private List<VoiceOverInfo> voiceOverInfos;


        public AudioClip GetVoiceOverByID(string voID)
        {
            foreach (var item in voiceOverInfos) {
                if (item.id.Equals(voID)) {
                    return item.voiceOver;
                }
            }

            return null;
        }



        [System.Serializable]
       public struct VoiceOverInfo
        {
            [SerializeField] public string id;
            [SerializeField] public AudioClip voiceOver;
        }
        
        
    }
}
