using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Event
{
    public abstract class InteractableClass : MonoBehaviour //add interface
    {
        private ItemsEnum itemId;
        [SerializeField]
        protected GameObject[] model;
        protected GameObject[] modelFx;
        public ItemsEnum[] stepsId;
        public bool isActive;
        public bool isBroken;
        public ItemsEnum ItemId { get => itemId; set => itemId = value; }

        protected void Awake()
        {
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
