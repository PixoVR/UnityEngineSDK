using System;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

public class BaseLobbyDoor : MonoBehaviour
{
    public event Action OnDoorOpenStarted; 
    public event Action OnDoorOpenFinished;
    
    [SerializeField] protected Scenario _scenario;
    [SerializeField] protected bool _isLoadScenarioScene = true;
    [SerializeField] protected int _openAngle = 100;
    
    private SceneLoader _sceneLoader;
    protected bool _isDoorOpen;
    
    public virtual void Start()
    {
        _sceneLoader = ServiceLocator.Resolve<SceneLoader>();
    }

    protected void RaiseOnDoorOpenStartedEvent()
    {
        OnDoorOpenStarted?.Invoke();
    }

    public virtual void DoorOpenHandle()
    {
        OnDoorOpenFinished?.Invoke();
            
        if (_isLoadScenarioScene)
        {
            StatesService.SaveState(new ScenarioState() 
            {
                CurrentScenario = _scenario 
            }); 

            _sceneLoader.LoadScene(Scene.Scenario);
        }
    }
}
