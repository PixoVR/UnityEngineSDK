using PixoVR.Event;
using PixoVR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{

    public class InfoUI : InteractableClass
    {
        [SerializeField]
        Toggle button;

        private void OnEnable()
        {
            button.onValueChanged.AddListener((value) => {
                if (IsActive)
                {
                    OnClickGrab();
                }
            });
        }
        private void OnDisable()
        {
            button.onValueChanged.RemoveListener((value) => { OnClickGrab(); });
        }
        private void OnClickGrab()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemId
            });
        }
        
        public override void Interactive(bool state)
        {

            IsActive = state;
            ShowModels();
            if (!state)
            {
                foreach (var item in correctModels)
                {
                    item.SetActive(state);
                }
            }

        }

    }
}