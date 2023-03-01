using System;
using System.Collections;
using System.Collections.Generic;
using _Project.Scripts.InteractableObjects.Keys;
using PixoVR.Audio;
using PixoVR.Core;
using PixoVR.Event;
using PixoVR.Vrinput;
using UnityEngine;

public class TruckEngineAudio : MonoBehaviour
{
    [SerializeField] private StarterKey _starterKey;
    [SerializeField] private Pedal _gasPedal;
    [SerializeField] private TruckDoor _truckDoor;
    [SerializeField] private Transform _engineCenter;
    [SerializeField] private string _clipKeyTurnedOn;
    [SerializeField] private string _clipStartEngine;
    [SerializeField] private string _workingEngineFx;
    [SerializeField] private string _workingOutsideEngineFx;
    
    public bool IsEngineStarted { get; private set; }

    private const float BASE_ENGINE_VOLUME = 0.3f;
    private const float ACCELERATED_ENGINE_VOLUME = 0.15f;
    private const float BASE_OUTSIDE_ENGINE_VOLUME = 0.7f;
    private const float ACCELERATOR_PITCH_MODIFIER = 0.8f;
    private bool _userInsideCabin = false;
    private AudioService _audioService;
    private int _engineAudioID = -1;
    private int _outsideEngineAudioID = -1;
   
    private void Start()
    {
        _audioService = ServiceLocator.Resolve<AudioService>();
        EventBetter.Listen(this, (PlayerInsideCabinEvent playerInsideCabin) =>
        {
            _userInsideCabin = true;
            SetEngineSoundBalance();
        });

        EventBetter.Listen(this, (PlayerOutsideCabinEvent playerOutsideCabin) =>
        {
            _userInsideCabin = false;
            SetEngineSoundBalance();
        });
        
        _starterKey.OnKeyInIgnitionPosition += KeyTurnedOn;
        _truckDoor.DoorOpen += OnDoorOpen;
        _truckDoor.DoorClosed += OnDoorClosed;
        _starterKey.OnKeyOnOffPosition += KeyTurnedOff;
        _starterKey.OnStopGrabKeyReleased += KeyReleased;
        _starterKey.OnStartEngineSuccessfully += StartedEngine;
        _starterKey.OnStartEngineUnsuccessfully += StartingEngine;;
    }

    private void OnDestroy()
    {
        EventBetter.Unlisten<PlayerOutsideCabinEvent>(this);
        EventBetter.Unlisten<PlayerInsideCabinEvent>(this);
        _starterKey.OnKeyInIgnitionPosition -= KeyTurnedOn;
        _truckDoor.DoorOpen -= OnDoorOpen;
        _truckDoor.DoorClosed -= OnDoorClosed;
        _starterKey.OnKeyOnOffPosition -= KeyTurnedOff;
        _starterKey.OnStopGrabKeyReleased -= KeyReleased;
        _starterKey.OnStartEngineSuccessfully -= StartedEngine;
        _starterKey.OnStartEngineUnsuccessfully -= StartingEngine;
    }

    private void Update()
    {
        if(IsEngineStarted)
            UpdateGasSound(_gasPedal.Value);
    }
    
    private void KeyTurnedOn()
    {
        Debug.Log("TruckEngineAudio::KeyTurnedOn");
        _audioService.PlayFX(_clipKeyTurnedOn);
    }
    
    private void KeyTurnedOff()
    {
        Debug.Log("TruckEngineAudio::KeyTurnedOff");
        IsEngineStarted = false;
        StopEngineSound();
        _audioService.PlayFX(_clipKeyTurnedOn);
    }

    private void KeyReleased()
    {
        Debug.Log("TruckEngineAudio::KeyReleased");
        if (!IsEngineStarted)
        {
            StopEngineSound();
        }
    }

    private void StartedEngine()
    {
        Debug.Log("TruckEngineAudio::StartedEngine");
        IsEngineStarted = true;
        PlayEngineSounds();
    }

    private void StartingEngine()
    {
        _audioService.PlayFX(_clipStartEngine);
    }

    private void OnDoorOpen()
    {
        SetEngineSoundBalance(true);
    }
    
    private void OnDoorClosed()
    {
        SetEngineSoundBalance();
    }

    private void StopEngineSound()
    {
        if (IsEngineStarted)
        {
            Debug.Log("TestAudio StopEngineSound");
            _audioService.StopFx(_clipStartEngine);
            _audioService.StopFx(_workingEngineFx);
            _audioService.StopFx(_workingOutsideEngineFx);
        }
    }
    
    private void PlayEngineSounds()
    {
        _engineAudioID = _audioService.PlaySpatiallyFX(_workingEngineFx, 0f, true, _engineCenter);
        _outsideEngineAudioID = _audioService.PlaySpatiallyFX(_workingOutsideEngineFx, 0, true, _engineCenter);
        SetEngineSoundBalance();
    }

    private void SetEngineSoundBalance(bool doorOpen = false)
    {
        if (_engineAudioID != -1 && _outsideEngineAudioID != -1 && IsEngineStarted)
        {
            _audioService.SetSfxVolume(_engineAudioID, _userInsideCabin && !doorOpen ? BASE_ENGINE_VOLUME : 0f);
            _audioService.SetSfxVolume(_outsideEngineAudioID, !_userInsideCabin || doorOpen ? BASE_OUTSIDE_ENGINE_VOLUME : 0f);
        }
    }

    private void UpdateGasSound(float gasValue)
    {
        if (_engineAudioID != -1 && IsEngineStarted)
        {
            Debug.Log($"UpdateGasSound {gasValue}");
            _audioService.SetSfxVolume(_engineAudioID, BASE_ENGINE_VOLUME + gasValue * ACCELERATED_ENGINE_VOLUME);
            _audioService.SetSfxPitch(_engineAudioID,  1f + gasValue * ACCELERATOR_PITCH_MODIFIER);
        }
    }
}
