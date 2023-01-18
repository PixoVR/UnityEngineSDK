using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class BlinkObject : MonoBehaviour
    {
        [SerializeField] private GameObject gameObject;
        [SerializeField] private float delay = 0.5f;
        
        private void OnEnable()
        {
            StartCoroutine(Blink());
        }
        
        private IEnumerator Blink()
        {
            if (delay == 0f) yield return null;
            while (delay != 0f)
            {
                gameObject.SetActive(false);
                
                yield return new WaitForSeconds(delay);
                
                gameObject.SetActive(true);
                
                yield return new WaitForSeconds(delay);
            }
        }
    }
}
