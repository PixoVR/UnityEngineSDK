using PixoVR.Event;

namespace PixoVR.Vrinput
{
    public class CabineUIInteractable : Interactable
    {
        public override void Interactive(bool state)
        {
            IsActive = state;

            foreach (var item in correctModels)
            {
                item.SetActive(state);
            }
        }
    }
}