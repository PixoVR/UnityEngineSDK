using System;
using System.Collections;
using PixoVR.Event;
using PixoVR.Core;
using PixoVR.Core.Fade;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class Respawn : InteractableClass
    {
        [SerializeField] private bool startScene;
        [SerializeField] private float delay = 1f;
        private FadeEffect fadeEffect;
        protected TeleportService teleportService;

        public override void Start()
        {
            base.Start();
            StartCoroutine(StartRespawn());
        }
        
        IEnumerator StartRespawn()
        {
            yield return new WaitForSeconds(delay);
            fadeEffect = ServiceLocator.Resolve<FadeEffect>();
            teleportService = ServiceLocator.Resolve<TeleportService>();
            if (startScene)
            {
                ActivateSetCallback(null);
            }
        }

        public override void ActivateSetCallback(Action callback)
        {
            if (startScene)
            {
                Teleport();
                fadeEffect.Fade(FadeAction.FadeOut, null);
            }
            else
            {
                fadeEffect.Fade(FadeAction.FadeInAndOut, () => { callback?.Invoke(); }, Teleport);
            }
        }

        protected virtual void  Teleport()
        {
            teleportService.Teleport(this.transform.position, this.transform.rotation);
        }
    }
}