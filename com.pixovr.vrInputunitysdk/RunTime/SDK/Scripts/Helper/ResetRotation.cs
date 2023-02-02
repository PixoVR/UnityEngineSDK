using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ResetRotation : MonoBehaviour
{
   [SerializeField] private float _resetAnimationTime = 0;
   
   private Quaternion _initRotation;

   private void Awake()
   {
      _initRotation = transform.localRotation;
   }

   public void Reset()
   {
      transform.DOLocalRotate(_initRotation.eulerAngles, _resetAnimationTime);
   }
}
