using Autohand;
using DG.Tweening;
using PixoVR.Core;
using PixoVR.Event;
using System;
using UnityEngine;

public class LobbyDoor : BaseLobbyDoor
{
    [SerializeField] private PhysicsGadgetLever _outsideDoorHandle;
    [SerializeField] private PhysicsGadgetLever _insideDoorHandle;
    [SerializeField] private Transform _pivot;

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

        RaiseOnDoorOpenStartedEvent();
        _pivot.DOLocalRotate(new Vector3(0, _openAngle, 0), 2f).OnComplete(DoorOpenHandle);
    }

    private void RemoveJointFromHandles()
    {
        _outsideDoorHandle.GetComponent<Rigidbody>().isKinematic = true;
        _insideDoorHandle.GetComponent<Rigidbody>().isKinematic = true;
    }
}
