using PixoVR.Core;
using PixoVR.Event;

namespace PixoVR.Vrinput
{
    public class DoorHandle : InteractableClass
    {
        public void OnPressed()
        {
            if (IsActive)
            {
                OnClickGrab(ItemId);
            }
        }
        
        private void OnClickGrab(ItemsEnum itemId)
        {
            if (itemId >= 0)
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = itemId
                });
            }
        }
    }
}
