using System;
using DG.Tweening;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class PedalActionsSequencesFactory
    {
        private Transform _transform;
        private int _pushInAngle;

        public PedalActionsSequencesFactory(Transform transform, int pushInAngle)
        {
            _transform = transform;
            _pushInAngle = pushInAngle;
        }

        public Sequence GetSequence(PedalState pedalState, Action OnComplete = null)
        {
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
        
        private Sequence GetPumpSequence(Action OnComplete)
        {
            return DOTween.Sequence()
                .Append(_transform.DORotate(new Vector3(0, _transform.eulerAngles.y, _pushInAngle), 1))
                .Append(_transform.DORotate(new Vector3(0, _transform.eulerAngles.y, 0), 1))
                .SetAutoKill(false).SetLoops(-1, LoopType.Restart)
                .OnComplete(() =>
                {
                    OnComplete?.Invoke();
                });
        }
    }
}