using Codice.Client.Common.Locks;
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
        [FormerlySerializedAs("isActive")] public bool IsActive;
        [FormerlySerializedAs("isBroken")] public bool IsBroken;

        public ItemsEnum ItemId { get; set; }

        public virtual void Interactive(bool state)
        {
            IsActive = state;
           /* foreach (var item in model)
            {
                item.SetActive(state);
            }*/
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

        public virtual void OpenInspectionMenu(string quizId)
        {
        }

        public virtual void GenerateBreakdown(int percentBroke)
        {
            IsBroken = Random.Range(0, 100) >= percentBroke;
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