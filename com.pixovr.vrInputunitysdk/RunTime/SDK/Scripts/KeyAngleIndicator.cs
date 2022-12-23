using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KeyAngleIndicator : MonoBehaviour
{
    [SerializeField]
    private Image _indicator;

    public void SetIndicatorColor(Color color)
    {
        _indicator.color = color;
    }
}
