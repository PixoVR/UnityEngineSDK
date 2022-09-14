using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace PicoVR.Core.Fade
{
    public class FadeEffect : MonoBehaviour
    {
        [SerializeField] private Image _fadeImage;

        public void Fade(FadeAction fadeAction, float duration, Action onComplete = null)
        {
            switch (fadeAction)
            {
                case FadeAction.FadeIn:
                    FadeIn(duration, onComplete);
                    break;
                case FadeAction.FadeOut:
                    FadeOut(duration, onComplete);
                    break;
                case FadeAction.FadeInAndOut:
                    FadeInAndOut(duration, onComplete);
                    break;
                case FadeAction.FadeOutAndIn:
                    FadeOutAndIn(duration, onComplete);
                    break;
            }
        }

        private void FadeIn(float duration, Action onComplete)
        {
            _fadeImage.DOFade(1f, duration).OnComplete(() =>
            {
                onComplete.Invoke();
            });
        }

        private void FadeOut(float duration, Action onComplete)
        {
            _fadeImage.DOFade(0f, duration).OnComplete(() =>
            {
                onComplete.Invoke();
            });
        }

        private void FadeInAndOut(float duration, Action onComplete)
        {
            var sequence = DOTween.Sequence();

            sequence.Append(_fadeImage.DOFade(1f, duration));

            sequence.AppendInterval(1f);

            sequence.Append(_fadeImage.DOFade(0f, duration));

            sequence.OnComplete(() =>
            {
                onComplete.Invoke();
            });
        }

        private void FadeOutAndIn(float duration, Action onComplete)
        {
            var sequence = DOTween.Sequence();

            sequence.Append(_fadeImage.DOFade(0f, duration));

            sequence.AppendInterval(1f);

            sequence.Append(_fadeImage.DOFade(1f, duration));

            sequence.OnComplete(() =>
            {
                onComplete.Invoke();
            });
        }
    }

    public enum FadeAction
    {
        FadeIn,
        FadeOut,
        FadeInAndOut,
        FadeOutAndIn
    }
}

