using Autohand;
using DG.Tweening;
using PixoVR.Core;
using PixoVR.Event;
using System;
using UnityEngine;

public class LobbyDoor : MonoBehaviour
{
    [SerializeField]
    private Scenario _scenario;

    [SerializeField]
    private PhysicsGadgetLever _outsideDoorHandle;

    [SerializeField]
    private PhysicsGadgetLever _insideDoorHandle;

    [SerializeField]
    private Transform _pivot;
    
    [SerializeField]
    private int _openAngle = 45;

    private SceneLoader _sceneLoader;

    private bool _isDoorOpen;

    [SerializeField]
    private bool _isLoadScenarioScene = true;

    private void Start()
    {
        _sceneLoader = ServiceLocator.Resolve<SceneLoader>();
    }

    private void OnEnable()
    {
        _outsideDoorHandle.OnMin.AddListener(_PhysicsGadgetLeverGrabbed);
    }

    private void OnDisable()
    {
        _outsideDoorHandle.OnMin.RemoveListener(_PhysicsGadgetLeverGrabbed);
    }

    private void _PhysicsGadgetLeverGrabbed()
    {
        if (_isDoorOpen) return;

        _isDoorOpen = true;

        RemoveJointFromHandles();

        _pivot.DOLocalRotate(new Vector3(0, _openAngle, 0), 2f).OnComplete(() =>
        {
            if (_isLoadScenarioScene)
            {
                StatesService.SaveState(new ScenarioState() 
                {
                    CurrentScenario = _scenario 
                }); 

                _sceneLoader.LoadScene(Scene.Scenario);
            }
        });
    }

    private void RemoveJointFromHandles()
    {
        _outsideDoorHandle.GetComponent<Rigidbody>().isKinematic = true;
        _insideDoorHandle.GetComponent<Rigidbody>().isKinematic = true;
    }
}
