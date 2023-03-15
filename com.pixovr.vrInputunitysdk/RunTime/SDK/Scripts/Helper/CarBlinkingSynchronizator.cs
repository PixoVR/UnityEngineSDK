using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class CarBlinkingSynchronizator : MonoBehaviour
    {
        [SerializeField] protected float blinkDelay = 0.3f;

        private Coroutine _blinkingCoroutine;

        private event Action LampTurnOn;

        private event Action LampTurnOff;

        public void Sync(Action onLampTurnOn, Action onLampTurnOff)
        {
            if (_blinkingCoroutine == null)
            {
                _blinkingCoroutine = StartCoroutine(StartBlinkingCoroutine());
            }

            LampTurnOn += onLampTurnOn;
            LampTurnOff += onLampTurnOff;
        }

        public void SyncOut(Action onLampTurnOn, Action onLampTurnOff)
        {
            LampTurnOn -= onLampTurnOn;
            LampTurnOff -= onLampTurnOff;

            if (LampTurnOn == null)
            {
                StopBlinkingCoroutine();
            }
        }

        private void StopBlinkingCoroutine()
        {
            if (_blinkingCoroutine == null) return;

            StopCoroutine(_blinkingCoroutine);

            _blinkingCoroutine = null;
        }

        private IEnumerator StartBlinkingCoroutine()
        {
            while (true)
            {
                LampTurnOn?.Invoke();

                yield return new WaitForSeconds(blinkDelay);

                LampTurnOff?.Invoke();

                yield return new WaitForSeconds(blinkDelay);
            }
        }
    }
}
