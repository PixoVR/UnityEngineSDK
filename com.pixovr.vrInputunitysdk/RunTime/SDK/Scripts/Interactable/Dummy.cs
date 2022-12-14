using PixoVR.Event;

namespace PixoVR.Vrinput
{
    public class Dummy : InteractableClass
    {
        public override void Interactive(bool state)
        {
            IsActive = state;
            ShowHideModel(state);
        }
        

        private void ShowHideModel(bool state)
        {
            foreach (var model in correctModels)
            {
                model.SetActive(state);
            }
        }
    }
}
