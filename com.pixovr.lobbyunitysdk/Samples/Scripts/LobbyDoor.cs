using Autohand;
using DG.Tweening;
using PixoVR.Core;
using PixoVR.Event;
using System;
using UnityEngine;

public class LobbyDoor : MonoBehaviour
{
    private const int OPEN_ANGLE = 45;

    [SerializeField]
    private Scenario _scenario;

    [SerializeField]
    private PhysicsGadgetLever _outsideDoorHandle;

    [SerializeField]
    private PhysicsGadgetLever _insideDoorHandle;

    [SerializeField]
    private Transform _pivot;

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

        _pivot.DOLocalRotate(new Vector3(0, OPEN_ANGLE, 0), 2f).OnComplete(() =>
        {
            if (_isLoadScenarioScene)
            {
                StatesService<ScenarioState>.SaveState(new ScenarioState() 
                {
                    CurrentScenario = _scenario 
                }); ;

                _sceneLoader.LoadScene(Scene.Scenario);
            }
        });
    }

    private void RemoveJointFromHandles()
    {
        Destroy(_outsideDoorHandle);
        Destroy(_outsideDoorHandle.GetComponent<HingeJoint>());
        Destroy(_outsideDoorHandle.GetComponent<Rigidbody>());

        Destroy(_insideDoorHandle);
        Destroy(_insideDoorHandle.GetComponent<HingeJoint>());
        Destroy(_insideDoorHandle.GetComponent<Rigidbody>());
    }
}
