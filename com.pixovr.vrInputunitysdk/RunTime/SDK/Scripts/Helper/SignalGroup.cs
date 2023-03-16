using System;
using System.Collections.Generic;
using PixoVR.Core;
using PixoVR.Event;
using PixoVR.Vrinput;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixoVR.Vrinput
{
    public class SignalGroup : MonoBehaviour
    {
        [SerializeField] private ConfigurableSteps gadgetlever;

        [System.Serializable]
        private class targetInteractive
        {
            public List<InteractableClass> item = new List<InteractableClass>();
        }

        [System.Serializable]
        public class ItemGroup
        {
            public List<ItemsEnum> Item;
        }

        [System.Serializable]
        public class InteractableGroup
        {
            public List<ItemsEnum> InteractableClass = new List<ItemsEnum>();
        }

        [SerializeField] private List<ItemGroup> itemSteps;
        [SerializeField] private List<targetInteractive> interactiveSteps = new List<targetInteractive>();
        private Dictionary<ItemsEnum, int> quickSearch = new Dictionary<ItemsEnum, int>();

        private void RegisterItems(ItemsEnum item, InteractableClass interactableClass)
        {
            int step = -1;
            if (quickSearch.TryGetValue(item, out step))
            {
                interactiveSteps[step].item.Add(interactableClass);
            }

            Debug.Log("Registered in step:" + step + " " + item.ToString(), interactableClass.gameObject);
        }

        private void SortGroup()
        {
            for (int i = 0; i < itemSteps.Count; i++)
            {
                foreach (var item in itemSteps[i].Item)
                {
                    quickSearch.TryAdd(item, i);
                }
            }
        }

        private void Awake()
        {
            for (int i = 0; i < itemSteps.Count; i++)
            {
                interactiveSteps.Add(new targetInteractive());
            }

            SortGroup();
            EventBetter.Listen(this, (ItemInformation msg) => RegisterItems(msg.Item, msg.InteractableClass));
        }

        private void Start()
        {
            if (gadgetlever == null)
            {
                gadgetlever = GetComponent<ConfigurableSteps>();
            }

            for (int i = 0; i < gadgetlever.StepEvents.Length; i++)
            {
                int j = i;

                gadgetlever.StepEvents[j] += () => { ShowbyIndex(j); };
            }
        }
[ContextMenu("Show interactiveSteps 0")]
        private void TestShow()
        {
            ShowbyIndex(0);
        }
        private void ShowbyIndex(int index)
        {
            for (int i = 0; i < interactiveSteps.Count; i++)
            {
                foreach (var item in interactiveSteps[i].item)
                {
                    item.Interactive(i == index);
                }
            }
        }
    }
}