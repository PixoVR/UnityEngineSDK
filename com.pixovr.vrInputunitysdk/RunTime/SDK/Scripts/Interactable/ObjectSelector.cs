using System;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class ObjectSelector : InteractableClass
    {
        [SerializeField] private string buttonsNum;
        [SerializeField] private string lampsNum;
        [SerializeField] private Button[] buttons;
        [SerializeField] private InteractableClass[] lamps;
        [SerializeField] private ItemsEnum[] lampItems;
        [SerializeField] private RegisterItem register;

        [ContextMenu("Setup Items")]
        private void SetupItems()
        {
            if (register != null)
            {
                register = GetComponent<RegisterItem>();
            }

            string[] s = buttonsNum.Split(';');
            StepsId = new ItemsEnum[s.Length];
            for (int i = 0; i < StepsId.Length; i++)
            {
                int n = Int32.Parse(s[i]);
                StepsId[i] = (ItemsEnum)n;
            }

            s = lampsNum.Split(';');
            Debug.Log(lampsNum + "  " + s.Length + "   " + s);
            lampItems = new ItemsEnum[s.Length];
            for (int i = 0; i < s.Length; i++)
            {
                int n = Int32.Parse(s[i]);
                lampItems[i] = (ItemsEnum)n;
            }
        }

        private void Start()
        {
            for (int i = 0; i < lampItems.Length; i++)
            {
                lamps[i].ItemId = lampItems[i];
                register.Register(lampItems[i], lamps[i]);
            }
      
            for (int i = 0; i < buttons.Length; i++)
            {
                int step = i;
                buttons[i].onClick.AddListener(() =>
                {
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = StepsId[step]
                    });
                });
            }
        }
    }
}