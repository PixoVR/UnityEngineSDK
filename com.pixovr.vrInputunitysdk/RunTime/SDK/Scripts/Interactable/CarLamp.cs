using System;
using System.Collections;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;


namespace PixoVR.Vrinput
{
    public class CarLamp : InteractableClass
    {
        [SerializeField] protected float blinkBrokenDelay = 0.1f;
        [SerializeField] protected float blinkCorrectDelay = 0.3f;
        [SerializeField] protected bool ifBrokenTurnOff = true;

        [SerializeField]
        private bool _isBlinkingSynchronized;

        private CarBlinkingSynchronizator _carBlinkingSynchronizator;

        private Action _syncDelegate;
        private Action _syncOutDelegate;
        private Coroutine _syncoutBlinkingCoroutine;

        private void Start()
        {
            _carBlinkingSynchronizator = ServiceLocator.Resolve<CarBlinkingSynchronizator>();
        }

        public override void Interactive(bool state)
        {
            IsActive = state;
            ActivateModel(state);
        }

        private void ActivateModel(bool isActive)
        {
            foreach (var model in correctModels)
            {
                model.SetActive(isActive && (!IsBroken || !ifBrokenTurnOff));
            }

            foreach (var model in brokenModels)
            {
                model.SetActive(isActive && IsBroken && !ifBrokenTurnOff);
            }

            StopSyncoutCoroutine();

            if (_isBlinkingSynchronized)
            {
                _carBlinkingSynchronizator.SyncOut(_syncDelegate, _syncOutDelegate);

                if (isActive && !IsBroken)
                {
                    _syncDelegate = delegate
                    {
                        TurnOnOffState(true);
                    };

                    _syncOutDelegate = delegate
                    {
                        TurnOnOffState(false);
                    };

                    _carBlinkingSynchronizator.Sync(_syncDelegate, _syncOutDelegate);
                }
            }

            else
            {
                if (IsBroken)
                {
                    if (blinkBrokenDelay == 0)
                    {
                        TurnOnOffState(true);
                    }
                    else
                    {
                        _syncoutBlinkingCoroutine = StartCoroutine(StartSyncOutBlinking(blinkBrokenDelay));
                    }
                }

                else
                {
                    if (blinkCorrectDelay == 0)
                    {
                        TurnOnOffState(true);
                    }
                    else
                    {
                        _syncoutBlinkingCoroutine = StartCoroutine(StartSyncOutBlinking(blinkCorrectDelay));
                    }
                }
            }
        }

        private void StopSyncoutCoroutine()
        {
            if (_syncoutBlinkingCoroutine != null)
            {
                StopCoroutine(_syncoutBlinkingCoroutine);

                _syncoutBlinkingCoroutine = null;
            }
        }

        private IEnumerator StartSyncOutBlinking(float blinkingDelay)
        {
            while (true)
            {
                TurnOnOffState(false);

                yield return new WaitForSeconds(blinkingDelay);

                TurnOnOffState(true);

                yield return new WaitForSeconds(blinkingDelay);
            }
        }

        public override void SetDefaultState()
        {
            IsActive = true;
            Highlight(false);
        }

        public override void GenerateBreakdown(int percentBroke)
        {
            IsBroken = UnityEngine.Random.Range(0, 100) >= percentBroke;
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
    }
}