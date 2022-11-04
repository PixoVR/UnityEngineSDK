using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixoVR.Audio
{
    [CreateAssetMenu(menuName = "Scenarios Data Menu/Create VoiceOver Data", fileName = "VoiceOverData",  order = 3)]
    public class VoiceOverData : ScriptableObject
    {
        [SerializeField] private List<VoiceOverInfo> _voiceOverInfos;

        public AudioClip GetAudioClipVO(string voID)
        {
            var voiceOverInfo = _voiceOverInfos.SingleOrDefault(x => x.id == voID);
            if (voiceOverInfo == null)
            {
                Debug.LogError("AudioClip GetAudioClipVO is NULL");
                return null;
            }

            return voiceOverInfo.voiceOver;
        }
        
        public VoiceOverInfo GetDataVO(string voID)
        {
            VoiceOverInfo voiceOverInfo = _voiceOverInfos.SingleOrDefault(x => x.id == voID);
            return voiceOverInfo;
        }


        [System.Serializable]
       public class VoiceOverInfo
        {
            public string id;
            public AudioClip voiceOver;
            public string voiceOverText;
            public bool isGuided = true;
        }
    }
}
