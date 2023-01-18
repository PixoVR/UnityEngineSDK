using System.Collections;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class CarLamp : InteractableClass
    {
        [SerializeField] protected float blinkBrokenDelay = 0.1f;
        [SerializeField] protected float blinkCorrectDelay = 0.3f;
        [SerializeField] protected bool ifBrokenTurnOff = true;

        private Coroutine myCoroutine;
        
        public override void Interactive(bool state)
        {
            IsActive = state;
            ActivateModel(state);
        }

        private void ActivateModel(bool state)
        {
            foreach (var model in correctModels)
            {
                model.SetActive(state && (!IsBroken || !ifBrokenTurnOff));
            }

            foreach (var model in brokenModels)
            {
                model.SetActive(state && IsBroken && !ifBrokenTurnOff);
            }

            float delay = IsBroken ? blinkBrokenDelay : blinkCorrectDelay;

            if ((IsBroken && ifBrokenTurnOff) || (delay == 0))
            {
                if (myCoroutine != null)
                {
                    StopCoroutine(myCoroutine);
                    myCoroutine = null;
                }

                return;
            }
            
            if (myCoroutine != null)
            {
                StopCoroutine(myCoroutine);
                myCoroutine = null;
            }
            if (state)
            {
                myCoroutine = StartCoroutine(Blink());
            }
        }

        public override void SetDefaultState()
        {
            IsActive = true;
            Highlight(false);
        }

        public override void GenerateBreakdown(int percentBroke)
        {
            IsBroken = Random.Range(0, 100) >= percentBroke;
        }

        public override void RepairElement()
        {
            IsBroken = false;
            isInspected = true;
            ActivateModel(true);
        }

        public override void TurnOnOffState(bool turnOn)
        {
            foreach (var model in correctModels)
            {
                model.SetActive(turnOn && (!IsBroken || !ifBrokenTurnOff));
            }

            foreach (var model in brokenModels)
            {
                model.SetActive(turnOn && IsBroken && !ifBrokenTurnOff);
            }
        }

        private IEnumerator Blink()
        {
            float delay = IsBroken ? blinkBrokenDelay : blinkCorrectDelay;

            while (delay != 0f && IsActive)
            {
                TurnOnOffState(false);

                yield return new WaitForSeconds(delay);

                TurnOnOffState(true);

                yield return new WaitForSeconds(delay);
            }
        }
    }
}