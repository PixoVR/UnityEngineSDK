using System.Collections;
using System.Collections.Generic;
using Autohand;
using Autohand.Demo;
using UnityEngine;

public class RotatePlayer : MonoBehaviour
{
    [SerializeField] private XRHandControllerLink[] _turnControllers;
    [SerializeField] private AutoHandPlayer _player;

    [Header("Input")]
    [SerializeField] private Common2DAxis _turnAxis;

        
    private void Update()
    {
        _player.Turn(GeSumTurnValue());
    }

    private float GeSumTurnValue()
    {
        float turn = 0;

        foreach (var controller in _turnControllers)
        {
            turn += controller.GetAxis2D(_turnAxis).x;
        }

        return turn;
    }
}
