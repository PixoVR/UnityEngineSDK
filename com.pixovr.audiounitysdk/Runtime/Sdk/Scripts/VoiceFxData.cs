using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixoVR.Audio
{
    [CreateAssetMenu(fileName = "VoiceFxData", menuName = "CreateVoiceFxData", order = 5)]
    public class VoiceFxData : ScriptableObject
    {
        [SerializeField] private List<VoiceOverInfo> _voiceOverInfos;
        
        public AudioClip GetVoiceOverByID(string voID)
        {
            return (from item in _voiceOverInfos where item.id.Equals(voID) select item.voiceOver).FirstOrDefault();
        }
        

        [System.Serializable]
       public struct VoiceOverInfo
        {
            public string id;
            public AudioClip voiceOver;
        }
    }
}
