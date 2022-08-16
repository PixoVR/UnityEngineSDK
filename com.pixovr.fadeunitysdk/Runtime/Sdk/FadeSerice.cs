using PixoVR.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FadeSerice : MonoBehaviour
{
    public Animator fadeAnimator;
    public RawImage fade;

   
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


