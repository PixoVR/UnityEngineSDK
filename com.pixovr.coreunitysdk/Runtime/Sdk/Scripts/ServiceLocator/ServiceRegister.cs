using PixoVR.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Core
{
    public class ServiceRegister : MonoBehaviour
    {
        [SerializeField]
        MonoBehaviour service;
        // Start is called before the first frame update
        void Awake()
        {
            ServiceLocator.Register(service);
        }
    }
}
