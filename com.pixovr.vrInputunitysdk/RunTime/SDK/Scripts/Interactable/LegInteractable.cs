using System;
using System.Threading;
using System.Threading.Tasks;
using _Project.Scripts.InteractableObjects.Legs;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class LegInteractable : InteractableClass
    {
        [SerializeField] private LegMovingController _leftLegMovingController;
        [SerializeField] private LegMovingController _rightLegMovingController;

        private CancellationTokenSource _cancellationTokenSource = new();
        
        public async override void TurnOnOffState(bool state)
        {
            await Task.Delay(TimeSpan.FromSeconds(2f), _cancellationTokenSource.Token);
            _leftLegMovingController.SetVisible(state);
            _rightLegMovingController.SetVisible(state);
        }

        private void OnApplicationQuit()
        {
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
        }
    }
}