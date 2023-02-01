using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PedalActionsSequencesFactory
    {
        private Transform _transform;
        private int _pushInAngle;

        private Dictionary<PedalSubState, Action> _pedalSubStates;

        public PedalActionsSequencesFactory(Transform transform, int pushInAngle)
        {
            _transform = transform;
            _pushInAngle = pushInAngle;
        }

        public Sequence GetSequence(PedalState pedalState, Action OnComplete = null, Dictionary<PedalSubState, Action> pedalSubStates = null)
        {
            _pedalSubStates = pedalSubStates;

            return pedalState switch
            {
                PedalState.PUSH_IN => GetPushInSequence(OnComplete),
                PedalState.RELEASE => GetReleaseSequence(OnComplete),
                PedalState.PARTIALLY_ENGAGE => GetPartiallyEngageSequence(OnComplete),
                PedalState.PUMP => GetPumpSequence(OnComplete),
                _ => throw new ArgumentOutOfRangeException(nameof(pedalState), pedalState, null)
            };
        }

        private Sequence GetPushInSequence(Action OnComplete)
        {
            return DOTween.Sequence(_transform.DORotate(new Vector3(0, _transform.eulerAngles.y, _pushInAngle), 1))
                .OnComplete(() =>
                {
                    OnComplete?.Invoke();
                });
        }

        private Sequence GetReleaseSequence(Action OnComplete)
        {
            return DOTween.Sequence(_transform.DORotate(new Vector3(0, _transform.eulerAngles.y, 0), 1))
                .OnComplete(() =>
                    {
                        OnComplete?.Invoke();
                    });
        }

        private Sequence GetPartiallyEngageSequence(Action OnComplete)
        {
            return DOTween.Sequence(_transform.DORotate(new Vector3(0, _transform.eulerAngles.y, _pushInAngle / 2), 1))
                .OnComplete(() =>
                {
                    OnComplete?.Invoke();
                });
        }

        private Sequence GetPumpSequence(Action onComplete)
        {
            return DOTween.Sequence()
                .Append(_transform.DORotate(new Vector3(0, _transform.eulerAngles.y, _pushInAngle), 1).OnComplete(() =>
                {
                    if(_pedalSubStates.TryGetValue(PedalSubState.PumpDown,out Action action))
                    {
                        action?.Invoke();
                    }
                }))
                .Append(_transform.DORotate(new Vector3(0, _transform.eulerAngles.y, 0), 1).OnComplete(() =>
                {
                    if (_pedalSubStates.TryGetValue(PedalSubState.PumpUp, out Action action))
                    {
                        action?.Invoke();
                    }
                }))
                .SetAutoKill(false)
                .SetLoops(-1, LoopType.Restart)
                .OnComplete(() =>
                {
                    onComplete?.Invoke();
                });
        }
    }

    public class SubStateAction
    {
        public PedalSubState pedalSubState;

        public Action action;
    }
}