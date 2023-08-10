using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Sirenix.OdinInspector;
using UnityEngine;

namespace PixoVR.Audio
{
    /// <summary>
    /// Data that stores all information about voice overs
    /// </summary>
    [CreateAssetMenu(menuName = "Scenarios Data Menu/Create VoiceOver Data", fileName = "VoiceOverData", order = 3)]
    public class VoiceOverData : ScriptableObject
    {
        [SerializeField][Searchable] private List<VoiceOverInfo> _voiceOverInfos = new List<VoiceOverInfo>();

        /// <summary>
        /// Get voiceover audio clip by id
        /// </summary>
        /// <param name="voID"></param>
        /// <returns></returns>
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

        /// <summary>
        ///  Get voiceover info by id
        /// </summary>
        /// <param name="voID"></param>
        /// <returns></returns>
        public VoiceOverInfo GetDataVO(string voID)
        {
            VoiceOverInfo voiceOverInfo = _voiceOverInfos.SingleOrDefault(x => x.id == voID);

            return voiceOverInfo;
        }
#if UNITY_EDITOR
        public List<VoiceOverInfo> voiceOverInfos => _voiceOverInfos;

        private void OnValidate()
        {
            Debug.Log($"VoiceoverData {name} validation begin");

            for (int i = 0; i < _voiceOverInfos.Count; i++)
            {
                var v1 = _voiceOverInfos[i];

                if (Regex.IsMatch(v1.id, @"\p{IsCyrillic}"))
                {
                    Debug.LogError($"VoiceoverData {v1} Cyrillic symbol presented!!");
                }

                if (v1.voiceOver == null)
                {
                    Debug.LogError($"VoiceoverData {v1.id} audioData not presented");
                }

                // if (v1.voiceOverText.Equals(String.Empty))
                // {
                //     Debug.LogError($"VoiceoverData {v1} voiceOverText not presented");
                // }

                for (int j = i + 1; j < _voiceOverInfos.Count; j++)
                {
                    var v2 = _voiceOverInfos[j];

                    if (v1.id.Equals(v2.id))
                    {
                        Debug.LogError($"VoiceoverData data {v1.id} duplicates at position {i}:{j}");
                    }
                }
            }

            Debug.Log($"VoiceoverData {name} validation finish");
        }
#endif
    }
}