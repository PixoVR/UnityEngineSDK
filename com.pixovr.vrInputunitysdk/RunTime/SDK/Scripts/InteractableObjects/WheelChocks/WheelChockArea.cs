using System;
using JJKeller;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Truck.WheelChocks
{
    public class WheelChockArea : MonoBehaviour
    {
        private Outline _outline;

        public bool IsCorrect => _isCorrect;
        public bool IsNearWheel => _nearWheel;

        public bool IsAvailable { get; private set; } = true;

        [SerializeField] private bool _isCorrect;
        [SerializeField] private bool _nearWheel;

        [SerializeField] private MeshRenderer _meshRenderer;

        private void Start()
        {
            _outline = GetComponent<Outline>();
            _outline.enabled = false;
        }

        public void SetWheelChock(WheelChock wheelChock, bool needPlaySound = false)
        {
            Hide();
            wheelChock.SetChockPosition(transform.position, transform.rotation);
            wheelChock.SetChockArea(this);
            
            IsAvailable = false;
            
            if(needPlaySound)
                wheelChock.PlayChockSound();
        }

        public void RemoveWheelChock()
        {
            Show();
            IsAvailable = true;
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
            ProcessTriggerCollision(other);
        }
        
        private void OnTriggerStay(Collider other)
        {
            ProcessTriggerCollision(other);
        }

        private void ProcessTriggerCollision(Collider other)
        {
            var wheelChock = other.GetComponent<WheelChock>();

            if (wheelChock == null 
                || !IsAvailable
                || wheelChock.HasTarget) 
                return;

            wheelChock.SetIntersectWithArea(this);
        }

        private void OnTriggerExit(Collider other)
        {
            var wheelChock = other.GetComponent<WheelChock>();

            if (wheelChock == null) return;

            wheelChock.RemoveIntersectWithArea(this);
        }

        public void Show()
        {
            _meshRenderer.enabled = true;
        }

        public void Hide()
        {
            _meshRenderer.enabled = false;
        }
    }
}