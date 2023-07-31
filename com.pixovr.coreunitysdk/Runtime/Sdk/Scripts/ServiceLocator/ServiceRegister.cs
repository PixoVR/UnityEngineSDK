using PixoVR.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Core
{
    public class ServiceRegister : MonoBehaviour
    {
        [SerializeField]
        private MonoBehaviour service;

        private void Awake()
        {
            Debug.Log(gameObject.name);

            ServiceLocator.Register(service);
        }

        private void OnDestroy()
        {
            ServiceLocator.Unregister(service);
        }
    }
}
