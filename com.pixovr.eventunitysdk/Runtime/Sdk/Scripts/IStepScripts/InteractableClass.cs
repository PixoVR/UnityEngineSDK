using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PicoVR.Event
{
    public class InteractableClass : MonoBehaviour //add interface
    {
        [SerializeField]
        protected ItemsEnum _name;
        [SerializeField]
        protected GameObject[] model;
        private void Awake()
        {
            Register();
        }
        public void Register()
        {
            _name = GetComponent<RegisterItem>().itemId;
           
        }
        public virtual void Interactive(bool state)
        {
            foreach (var item in model)
            {
                item.SetActive(state);
            }
        }
        public virtual void Highlight(bool state)
        {
            int layer = LayerMask.NameToLayer("Outline");
            if (state == false)
            {
                layer = 0;
            }
            foreach (var item in model)
            {
                item.layer = layer;
            }
        }
        public virtual void Execute()
        { 
        }
    }
}
