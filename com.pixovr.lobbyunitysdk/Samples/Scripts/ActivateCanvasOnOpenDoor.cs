using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ActivateCanvasOnOpenDoor : MonoBehaviour
{
    [SerializeField] private BaseLobbyDoor _door;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private float _fadeDuration = 0.5f;

    private void Start()
    {
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
        _door.OnDoorOpenStarted += OnDoorOpenStarted;
    }

    private void OnDestroy()
    {
        _door.OnDoorOpenStarted -= OnDoorOpenStarted;
    }

    private void OnDoorOpenStarted()
    {
        _canvasGroup.DOFade(0, _fadeDuration).From().OnComplete(() =>
        {
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
        });
    }
}
