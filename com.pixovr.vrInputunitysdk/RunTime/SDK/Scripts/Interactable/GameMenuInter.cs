using PixoVR.Event;

namespace PixoVR.Vrinput
{
    public class GameMenuInter : InteractableClass
    {
        public override void TurnOnOffState(bool turnOn)
        {
            Highlight(turnOn);
        }
        
        public void TurnOffModel()
        {
            foreach (var model in correctModels)
            {
                model.SetActive(false);
            }
        }
    }
}
