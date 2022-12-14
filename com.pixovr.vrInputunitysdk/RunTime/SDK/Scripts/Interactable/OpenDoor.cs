using PixoVR.Event;
using PixoVR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixoVR.Vrinput
{

    public class OpenDoor : InteractableClass
    {
        [SerializeField]
        Button button;

        private void OnEnable()
        {
            button.onClick.AddListener(OnClickGrab);
        }
        private void OnDisable()
        {
            button.onClick.RemoveListener(OnClickGrab);
        }

        private void OnClickGrab()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemId
            });
        }
    }
}