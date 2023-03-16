using System;
using UnityEngine;

public class VoiceOverDublicatePanelTrigger : MonoBehaviour
{
    public event EventHandler<bool> PanelTriggered;

    public bool IsAvailable { get; private set; } = true;

    private void OnTriggerEnter(Collider other)
    {
        IsAvailable = false;

        PanelTriggered?.Invoke(this, IsAvailable);
    }

    private void OnTriggerExit(Collider other)
    {
        IsAvailable = true;

        PanelTriggered?.Invoke(this, IsAvailable);
    }
}
