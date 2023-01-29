using System;
using System.Collections;
using System.Collections.Generic;
using Autohand;
using DG.Tweening;
using PixoVR.Core;
using PixoVR.Event;
using UnityEngine;

public class ControlTestDoorsAutomatic : MonoBehaviour
{
    [SerializeField] private Scenario _scenario;
    [SerializeField] private Grabbable _leftDoorGrabbable;
    [SerializeField] private Grabbable _rightDoorGrabbable;
    [SerializeField] private int _openAngle = 100;
    [SerializeField] private float _openDuration = 2;
    [SerializeField] private bool _isLoadScenarioScene = true;
    
    private SceneLoader _sceneLoader;
    private bool _isDoorOpen;
    private Sequence _openSequence;

    private void Start()
    {
        _sceneLoader = ServiceLocator.Resolve<SceneLoader>();
        GenerateOpenSequence();
    }

    private void OnDestroy()
    {
        _openSequence.Kill();
    }

    private void OnEnable()
    {
        _leftDoorGrabbable.onGrab.AddListener(OnGrab);
        _rightDoorGrabbable.onGrab.AddListener(OnGrab);
    }

    private void OnDisable()
    {
        _leftDoorGrabbable.onGrab.RemoveListener(OnGrab);
        _rightDoorGrabbable.onGrab.RemoveListener(OnGrab);
    }

    private void GenerateOpenSequence()
    {
        _openSequence = DOTween.Sequence();
            _openSequence.Append(_leftDoorGrabbable.transform.DOLocalRotate(new Vector3(0, _openAngle, 0), _openDuration))
            .Join(_rightDoorGrabbable.transform.DOLocalRotate(new Vector3(0, -_openAngle, 0), _openDuration))
            .SetAutoKill(false)
            .Pause();
    }

    private void OnGrab(Hand hand, Grabbable grabbable)
    {
        if (_isDoorOpen)
        {
            return;
        }

        _isDoorOpen = true;
        DisableGrabbable();
        
        _openSequence.OnComplete(() =>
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
            
        _openSequence.PlayForward();
    }

    private void DisableGrabbable()
    {
        _leftDoorGrabbable.enabled = false;
        _rightDoorGrabbable.enabled = false;
    }
}
