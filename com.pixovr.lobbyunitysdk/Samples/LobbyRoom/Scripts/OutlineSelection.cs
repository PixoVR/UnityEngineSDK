using System.Collections;
using System.Collections.Generic;
using Autohand;
using JJKeller;
using UnityEngine;

public class OutlineSelection : MonoBehaviour
{
    [SerializeField] private DistanceGrabbable _distanceGrabbable;
    [SerializeField] private Outline _outline;

    void Start()
    {
        if (_distanceGrabbable == null)
        {
            Debug.LogWarning("Grabbable is not exist");
            return;
        }

        _distanceGrabbable.StartTargeting.AddListener(OnStartTargeting);

        _distanceGrabbable.StopTargeting.AddListener(OnStopTargeting);
    }

    private void OnStartTargeting(Hand hand, Grabbable grabbable)
    {
        Highlight(true);
    }

    private void OnStopTargeting(Hand hand, Grabbable grabbable)
    {
        Highlight(false);
    }
    
    public virtual void Highlight(bool state)
    {
        if (_outline == null)
        {
            Debug.LogWarning("Outline is not exist");
            return;
        }
            
        _outline.enabled = state;
    }
}