using System;
using System.Collections.Generic;
using JJKeller;
using PixoVR.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PixoVR.Event
{
    public abstract class InteractableClass : MonoBehaviour
    {
        public ItemsEnum ItemId; 
        public bool IsActive;
        public bool IsBroken;
        public ItemsEnum[] StepsId;
        [SerializeField] protected GameObject[] models;
        [SerializeField] private Outline _outline;

        public virtual void Interactive(bool state)
        {
            IsActive = state;
            ShowModels();
        }

        public virtual void Active(bool state)
        {
            IsActive = state;
        }

        protected void ShowModels()
        {
            if (models.Length > 0)
            {
                models[(int)ModelState.NORMAL].SetActive(true);
            }

            if ((IsBroken)&&(models.Length > 1))
            {
                models[(int)ModelState.NORMAL].SetActive(false);

                int randIndex = Random.Range(1, models.Length);
                for (int i = 1; i < models.Length; i++)
                {
                    models[i].SetActive(i == randIndex);
                }
            }
        }

        public virtual void Highlight(bool state)
        {
            if (_outline == null)
            {
                Debug.LogWarning("Outline is not exist");
                return;
            }
            
            _outline.enabled = state;
        }

        public virtual void OpenInspectionMenu(string quizId)
        {
        }
        
        public virtual void PrepareInspectionReport(List<InteractableClass> interactables)
        {
        }

        public virtual void SetDefaultState()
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

        
        //should be delete
        public virtual void ActivateSetCallback(Action callback)
        {
        }

        public virtual void TurnOnOffState(bool turnOn)
        {
        }
    }

    public enum ModelState
    {
        NORMAL = 0,
        BROKEN
    }
}