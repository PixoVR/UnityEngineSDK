using System.Collections;
using System.Collections.Generic;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    [RequireComponent(typeof(Image))]
    public class BlinkFx : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private float delay = 0.5f;
        [SerializeField] private string soundFx;
        private AudioService audioService;

        private void Awake()
        {
            if (image == null)
            {
                image = GetComponent<Image>();
            }
        }

        private void OnEnable()
        {
            InvokeRepeating("ToggleState", delay, delay);
            if (audioService != null)
            {
                GetAudioService().PlayFX(soundFx);
            }
        }

        public void ToggleState()
        {
            image.enabled = !image.enabled;
        }

        private AudioService GetAudioService()
        {
            if (audioService == null)
            {
                audioService = ServiceLocator.Resolve<AudioService>();
            }

            return audioService;
        }
    }
}