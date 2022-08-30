using PicoVR.Fade;
using UnityEngine;

namespace PixoVR.Core.Examples
{
    public class FadeRegister : MonoBehaviour
    {
        [SerializeField]
        FadeSerice fadeController;
        private void Awake()
        {
            ServiceLocator.Register(fadeController);
            //EventBetter.Listen(this, (FadeInEvent fade) => { fadeController.FadeIn(fade.callback); });
            //EventBetter.Listen(this, (FadeOutEvent fade) => { fadeController.FadeOut(fade.callback); });
        }
        private void OnDestroy()
        {
            ServiceLocator.Unregister(fadeController);
        }
    }
}
