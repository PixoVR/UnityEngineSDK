using System;
using PixoVR.Event;
using PixoVR.Core;
using UnityEngine;
using PixoVR.Core.Fade;

namespace PixoVR.Vrinput
{
    public class TeleportDestination : InteractableClass
    {
        private Camera mainCam;
        [SerializeField] private float minDist = 1f;

        public override void Awake()
        {
            base.Awake();
            mainCam = Camera.main;
        }

        public override void Interactive(bool state)
        {
            IsActive = state;
            SetModelState(state);
        }

        private void SetModelState(bool state)
        {
            foreach (var model in correctModels)
            {
                model.SetActive(state);
            }
        }

        private void Update()
        {
            if (!IsActive)
            {
                return;
            }

            Vector3 campos = mainCam.transform.position;
            campos.y = transform.position.y;
            if (Vector3.Distance(transform.position, campos) <= minDist)
            {
                SetModelState(false);
                IsActive = false;
                FinalCentredPosition();
            }
        }

        private void FinalCentredPosition()
        {
            ServiceLocator.Resolve<FadeEffect>().Fade(FadeAction.FadeInAndOut, null,
                () =>
                {
                    ServiceLocator.Resolve<TeleportService>()
                        .Teleport(this.transform.position, this.transform.rotation);
                    EventBetter.Raise(new TriggeredItemEvent()
                    {
                        item = ItemId
                    });
                });
        }

        public override void ActivateSetCallback(Action callback)
        {
            IsActive = true;
            ShowModels();
            callback?.Invoke();
        }
    }
}