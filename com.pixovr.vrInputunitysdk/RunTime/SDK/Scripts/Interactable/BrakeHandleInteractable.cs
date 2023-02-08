using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class BrakeHandleInteractable : InteractableClass
    {
        [SerializeField] private BrakeHandle _brakeHandle;
        [SerializeField] private GameObject _bungeeCord;
        [SerializeField] private Grabbable grabable;
        [SerializeField] private string clipJonnyBar;
        [SerializeField] private string clipAlreadyInspected;
        [SerializeField] private ItemsEnum[] items;

        private AudioService _audioService;
        private StepManager _stepManager;
        
        
        public override void Awake()
        {
            base.Awake();
            _brakeHandle.HandleOnDown += BrakeHandleOnHandleOnDown;
            _brakeHandle.HandleOnUp += BrakeHandleOnHandleOnUp;

            _bungeeCord.SetActive(false);
        }

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
            _stepManager = ServiceLocator.Resolve<StepManager>();
        }

        private void OnDestroy()
        {
            _brakeHandle.HandleOnDown -= BrakeHandleOnHandleOnDown;
            _brakeHandle.HandleOnUp -= BrakeHandleOnHandleOnUp;
        }

        private void BrakeHandleOnHandleOnUp()
        {
            _bungeeCord.SetActive(false);

            foreach (var item in items)
            {
                _stepManager.GetGameObjectByID(item).Interactive(false);
            }

            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemsEnum.BrakeHandleOff
            });
        }

        private void BrakeHandleOnHandleOnDown()
        {
            _bungeeCord.SetActive(true);
            bool isComplete = false;
            
            foreach (var item in items)
            {
                _stepManager.GetGameObjectByID(item).Interactive(true);
                if (!isComplete)
                {
                    isComplete = _stepManager.GetGameObjectByID(item).isInspected;
                }
            }

            if (!isComplete)
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = ItemsEnum.BrakeHandleOn
                });
            }
            else
            {
                EventBetter.Raise(new TriggeredItemEvent()
                {
                    item = ItemsEnum.ALREADY_INSPECTED
                });
                
                _audioService.PlayVoice(clipAlreadyInspected);
            }

            _audioService.PlayFX(clipJonnyBar);
        }

        public override void SetDefaultState()
        {
            _brakeHandle.ResetRotation();
            _bungeeCord.SetActive(false);
            foreach (var item in items)
            {
                _stepManager.GetGameObjectByID(item).Interactive(false);
            }
        }

        public override void Interactive(bool state)
        {
            IsActive = state;
            grabable.enabled = state;
            _brakeHandle.SetInteractive(state);
        }
    }
}