using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class TrailerAirSupply : InteractableClass
    {
        [SerializeField] private PhysicsGadgetButton _button;
        [SerializeField] private AudioService _audioService;
        [SerializeField] private GameObject _UI;
        
        [SerializeField] private ItemsEnum _currentState;
        
        
        
        

        private void Awake()
        {
            _button.OnPressed.AddListener(InteractedWithButton);
        }

        private void InteractedWithButton()
        {
            EventBetter.Raise(new TriggeredItemEvent()
            {
                item = ItemId
            });
        }

        private void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();
        }

        private void OnDestroy()
        {
            _button.OnPressed.RemoveListener(InteractedWithButton);
        }
    }
}
