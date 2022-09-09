using PixoVR.Core;
using UnityEngine;

namespace PixoVR.Event
{
    public abstract class InteractableClass : MonoBehaviour 
    {
        private ItemsEnum itemId;
        [SerializeField]
        protected GameObject[] model;
        public ItemsEnum[] stepsId;
        public bool isActive;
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

        public virtual void PlayForwardAnimation(bool forward = true)
        {
        }
        
        public virtual void OpenInspectionMenu()
        {
        }
        
        public virtual void OpenDescription()
        {
        }
        
        public virtual void GeneratBreakdown()
        {
        }
        
        public virtual void Execute()
        { 
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = itemId
            });
        }
    }
}
