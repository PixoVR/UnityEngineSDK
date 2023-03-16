using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{
    public class LightSelector : InteractableClass
    {
        [SerializeField]
        private Button[] buttons;
        private RegisterItem[] lamps;
        public override void Awake()
        {
            base.Awake();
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