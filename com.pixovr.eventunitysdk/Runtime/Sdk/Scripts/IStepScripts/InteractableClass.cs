using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixoVR.Event
{
    public abstract class InteractableClass : MonoBehaviour //add interface
    {
        [SerializeField] protected GameObject[] model;
        [SerializeField] protected GameObject[] modelBroken;
        public ItemsEnum[] StepsId;
        [FormerlySerializedAs("isActive")] public bool IsActive;
        [FormerlySerializedAs("isBroken")] public bool IsBroken;

        public ItemsEnum ItemId { get; set; }

        public virtual void Interactive(bool state)
        {
            IsActive = state;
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