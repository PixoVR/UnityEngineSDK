using System;
using Autohand;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Common
{
    [RequireComponent(typeof(HandTouchEvent))]
    public class ShowUIOnHandOver : MonoBehaviour
    {
        [SerializeField] private HandTouchEvent _handTouchEvent;
        [SerializeField] private GameObject _statePanel;

        private void OnEnable()
        {
            _handTouchEvent.HandStartTouch.AddListener(OnTouchBegin);
            _handTouchEvent.HandStopTouch.AddListener(OnTouchEnd);
        }

        private void OnDisable()
        {
            _handTouchEvent.HandStartTouch.RemoveListener(OnTouchBegin);
            _handTouchEvent.HandStopTouch.RemoveListener(OnTouchEnd);
        }
        
        private void OnTouchBegin(Hand hand)
        {
            _statePanel.SetActive(true);
        }

        private void OnTouchEnd(Hand hand)
        {
            _statePanel.SetActive(false);
        }
    }
}