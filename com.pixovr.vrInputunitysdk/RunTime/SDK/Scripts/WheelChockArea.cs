using System;
using JJKeller;
using UnityEngine;
using UnityEngine.Serialization;

public class WheelChockArea : MonoBehaviour
{
    private Outline _outline;
    public ChockAreaParam AreaParameter => areaParameter;

    public bool IsAvailable { get; set; } = true;

    [SerializeField] private ChockAreaParam areaParameter;

    [SerializeField] private MeshRenderer _meshRenderer;
    
    private void Start()
    {
        _outline = GetComponent<Outline>();

        _outline.enabled = false;
    }

    public void ShowOutline()
    {
        _outline.enabled = true;
    }

    public void HideOutline()
    {
        _outline.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        var wheelChock = other.GetComponent<WheelChock>();

        if (wheelChock == null) return;

        wheelChock.SetIntersectWithArea(this);
    }

    private void OnTriggerExit(Collider other)
    {
        var wheelChock = other.GetComponent<WheelChock>();

        if (wheelChock == null) return;

        HideOutline();

        wheelChock.RemoveIntersectWithArea(this);
    }

    public void Show()
    {
        IsAvailable = true;

        _meshRenderer.enabled = true;
    }

    public void Hide()
    {
        _meshRenderer.enabled = false;

        IsAvailable = false;
    }
}

[Serializable]
public enum ChockAreaParam
{
    OFF_THE_WHEEL = 0,
    FRONT_OF_DRIVE_WHEEL = 1,
    BACK_OF_DRIVE_WHEEL = 2
}