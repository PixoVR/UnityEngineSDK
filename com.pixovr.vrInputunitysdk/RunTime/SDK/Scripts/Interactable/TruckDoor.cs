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
        [SerializeField] private float delayBeforeClose;
        [SerializeField] private Collider _collider;

        private AudioService _audioService;

        public event Action DoorOpen; 
        public event Action DoorClosed; 

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        public override void PlayForwardAnimation(bool playForward, Action callback)
        {
            if (playForward)
            {
                _audioService.PlayFX(clipFx);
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
            transform.DOLocalRotate(Vector3.zero, 0.5f).OnComplete(() =>
            {
                DoorClosed?.Invoke();
                callback?.Invoke();
            });
        }

        private void Open(Action callback)
        {
            _collider.enabled = false;
            DoorOpen?.Invoke();
            transform.DOLocalRotate(new Vector3(0, _openAngle, 0), 0.5f).OnComplete(() =>
            {
                _collider.enabled = true;
                callback?.Invoke();
            });
        }
    }
}