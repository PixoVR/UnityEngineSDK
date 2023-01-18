using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PlayOnInteractVO : MonoBehaviour
    {
        [SerializeField] private string _audioClip;
        private AudioService _audioService;
        
        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        public void PlayVoiceOver()
        {
            EventBetter.Raise(new GuideVoiceOverPlayEvent()
            {
                    VoiceOverName = _audioClip
            });

            _audioService.PlayVoice(_audioClip);
        }

        public void PlayFX()
        {
            _audioService.PlayFX(_audioClip);
        }
    }
}
