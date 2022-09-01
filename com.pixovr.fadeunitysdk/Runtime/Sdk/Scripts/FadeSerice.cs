using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Fade
{
    public class FadeSerice : MonoBehaviour
    {
        public Animator fadeAnimator;
        public RawImage fade;

        private void Awake()
        {
            Setup();
        }
        public void Setup()
        {
            transform.SetParent(Camera.main.transform, false);
        }
        public void FadeIn(Action onComplete = null)
        {
            Debug.Log("fadein");
            fadeAnimator.SetTrigger("fadein");
            StartCoroutine(FadeOutLate(onComplete));
        }
        public void FadeOut(Action onComplete)
        {
            Debug.Log("fadeout");
            fadeAnimator.SetTrigger("fadeout");
            StartCoroutine(FadeOutLate(onComplete));
        }

        IEnumerator FadeOutLate(Action onComplete)
        {
            yield return new WaitForSeconds(2);
            onComplete?.Invoke();
        }
    }


}