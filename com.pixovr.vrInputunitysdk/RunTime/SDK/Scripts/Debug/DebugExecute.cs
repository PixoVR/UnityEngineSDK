using PixoVR.Event;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugExecute : MonoBehaviour
{
    InteractableClass interactive;
    private void OnEnable()
    {
        if (interactive == null)
        {
            interactive = GetComponent<InteractableClass>();
        }
        interactive.Execute();
    }
}
