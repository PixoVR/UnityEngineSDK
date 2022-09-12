using PixoVR.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixoVR.Event
{
    public abstract class InteractableClass : MonoBehaviour 
    {
        [SerializeField] protected GameObject[] model;
        [SerializeField] protected GameObject[] modelBroken;
        public ItemsEnum[] StepsId;
        public bool isActive;
        public bool isBroken;

        public ItemsEnum ItemId { get; set; }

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

        public virtual void OpenInspectionMenu()
        {
        }
        
        public virtual void GenerateBreakdown(int percentBroke)
        {
            isBroken = Random.Range(0, 100) >= percentBroke;
        }

        public virtual void PlayForwardAnimation(bool playForward)
        {
        }

        public virtual void Execute()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemId
            });
        }
    }
}
