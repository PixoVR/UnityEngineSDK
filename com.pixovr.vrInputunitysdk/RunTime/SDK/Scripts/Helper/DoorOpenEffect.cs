using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Audio;
using UnityEngine;
using PixoVR.Core;
using PixoVR.Event;

namespace PixoVR.Vrinput
{
    public class DoorOpenEffect : InteractableClass
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string clipFx;
        private AudioService audioService;
        public override void PlayForwardAnimation(bool playForward, Action callback)
        {
            StartCoroutine(ShowEffect(playForward, callback));
        }

        private IEnumerator ShowEffect(bool playForward, Action callback)
        {
            audioService= (audioService==null) ? ServiceLocator.Resolve<AudioService>() : audioService;
            audioService.PlayFX(clipFx);
            if (playForward)
            {
                animator.SetTrigger("effect");
            }
            else
            {
                animator.SetTrigger("return");
            }

           yield return new WaitForSeconds(1.5f);
         //  callback?.Invoke();
         Execute();
        }
    }
}