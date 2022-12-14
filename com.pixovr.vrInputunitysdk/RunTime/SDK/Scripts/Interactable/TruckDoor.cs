using System;
using System.Collections;
using DG.Tweening;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TruckDoor : InteractableClass
    {
        [SerializeField] private float _openAngle;
        [SerializeField] private string clipFx;
        private AudioService audioService;
        [SerializeField] private float delayBeforeClose;
        [SerializeField] private Collider _collider;

        public override void PlayForwardAnimation(bool playForward, Action callback)
        {
            audioService= (audioService == null) ? ServiceLocator.Resolve<AudioService>() : audioService;
            audioService.PlayFX(clipFx);
            
            if (playForward)
            {
                Open(callback);
            }
            else
            {
                StartCoroutine(CloseTheDoor(callback));
            }
        }
        
        private IEnumerator CloseTheDoor(Action callback)
        {
            yield return new WaitForSeconds(delayBeforeClose);
            transform.DOLocalRotate(new Vector3(0, 0, 0), 1f).OnComplete(callback.Invoke);

        }
        
        public void Open(Action callback)
        {
            _collider.enabled = false;
            transform.DOLocalRotate(new Vector3(0, _openAngle, 0), 1f).OnComplete(() =>
            {
                _collider.enabled = true;
                callback?.Invoke();
            });
        }

        public void Close(Action callback)
        {
            _collider.enabled = false;
            transform.DOLocalRotate(new Vector3(0, 0, 0), 1f).OnComplete(() =>
            {
                _collider.enabled = true;
                callback?.Invoke();
            });
        }
    }
}
