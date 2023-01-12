using PixoVR.Event;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugExecute : MonoBehaviour
{
    Interactable interactive;
    private void OnEnable()
    {
        if (interactive == null)
        {
            interactive = GetComponent<Interactable>();
        }
        interactive.Execute();
    }
}
