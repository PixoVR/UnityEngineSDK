using System;
using PixoVR.Core;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace PixoVR.Event
{
    public abstract class InteractableClass : MonoBehaviour
    {
        [SerializeField] protected GameObject[] model;
        public ItemsEnum[] StepsId;
        [FormerlySerializedAs("isActive")] public bool IsActive;

        [FormerlySerializedAs("isBroken")] public bool IsBroken;
        [SerializeField] private Action _callback;
        public ItemsEnum ItemId;// { get; set; }

        public virtual void Interactive(bool state)
        {
            IsActive = state;
            ShowModels();
        }

        protected void ShowModels()
        {
            if (model.Length <= 1)
            {
                if (model.Length > 0)
                {
                    model[0].SetActive(true);
                }

                return;
            }

            int randIndex = IsBroken ? Random.Range(1, model.Length) : 0;
            for (int i = 0; i < model.Length; i++)
            {
                model[i].SetActive(i == randIndex);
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

        public virtual void OpenInspectionMenu(string quizId)
        {
        }

        public virtual void GenerateBreakdown(int percentBroke)
        {
            IsBroken = Random.Range(0, 100) >= percentBroke;
        }

        public virtual void PlayForwardAnimation(bool playForward, Action callback)
        {
            callback?.Invoke();
        }

        public virtual void Execute()
        {
            Debug.Log("Execute Raise X" + (int)ItemId + " " + ItemId);
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemId
            });
        }

        public virtual void ActivateSetCallback(Action callback)
        {
            this._callback = callback;
            OnActivateSetCallback();
        }

        public virtual void OnActivateSetCallback()
        {
        }
    }
}