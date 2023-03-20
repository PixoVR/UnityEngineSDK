using System;
using System.Collections;
using System.Collections.Generic;
using PixoVR.Core;
using UnityEngine;

public class ReferenceResolver : MonoBehaviour
{
   [SerializeField] private List<MonoBehaviour> _referenceToRegister;
   
   private void Awake()
   {
      foreach (var reference in _referenceToRegister)
      {
         Debug.Log($"Registering reference {gameObject.name}");
         ServiceLocator.Register(reference);
      }
   }

   private void OnDestroy()
   {
      foreach (var reference in _referenceToRegister)
      {
         Debug.Log($"Unregistering reference {gameObject.name}");
         ServiceLocator.Unregister(reference);
      }
   }
}
