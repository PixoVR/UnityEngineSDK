using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixoVR.Audio
{
    [CreateAssetMenu(menuName = "Scenarios Data Menu/Create VoiceOver Data", fileName = "VoiceOverData",  order = 3)]
    public class VoiceOverData : ScriptableObject
    {
        [SerializeField] private List<VoiceOverInfo> _voiceOverInfos;

        public AudioClip GetVoiceOverByID(string voID)
        {
            AudioClip audioClip = _voiceOverInfos.SingleOrDefault(x => x.id == voID).voiceOver;
            return audioClip;
        }
        

        [System.Serializable]
       public struct VoiceOverInfo
        {
            public string id;
            public AudioClip voiceOver;
        }
    }
}
