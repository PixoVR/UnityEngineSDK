using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Truck.WheelChocks
{
    public class WheelChockController : MonoBehaviour
    {
        [SerializeField] private List<WheelChock> _wheelChocks;
        [SerializeField] private List<WheelChockArea> _wheelAreas;
        [SerializeField] private List<InitialChocksPosition> _initialChocksPositions;
        [SerializeField] private float _timeAwaitingChockOnGround = 1;

        private CancellationTokenSource _cancellationTokenSource = new();


        private void Start()
        {
            _initialChocksPositions.ForEach(x => x.area.SetWheelChock(x.chock));
            _wheelChocks.ForEach(x => x.OnBrokenToGround += ProcessWheelChocksOnGround);
        }

        private async void ProcessWheelChocksOnGround(WheelChock wheelChock)
        {
            await Task.Delay(TimeSpan.FromSeconds(_timeAwaitingChockOnGround), _cancellationTokenSource.Token);

            var occupiedArea = _wheelAreas.FirstOrDefault(x => !x.IsAvailable);

            WheelChockArea area = null;
            
            if (occupiedArea != null)
            {
                area = !occupiedArea.IsCorrect ? 
                    _wheelAreas.Where(x => x.IsCorrect).FirstOrDefault()
                    : _wheelAreas.Where(x => !x.IsCorrect && !x.IsNearWheel).FirstOrDefault();
            }
            else
            {
                area = _wheelAreas.Where(x => !x.IsCorrect && !x.IsNearWheel).FirstOrDefault();
            }
            
            area?.SetWheelChock(wheelChock, true);
        }

        public void OnDestroy()
        {
            _wheelChocks.ForEach(x => x.OnBrokenToGround -= ProcessWheelChocksOnGround);    
            
            if(!_cancellationTokenSource.IsCancellationRequested)
                _cancellationTokenSource.Cancel();
            
            _cancellationTokenSource.Dispose();
        }
    }

    [Serializable]
    public class InitialChocksPosition
    {
        public WheelChock chock;
        public WheelChockArea area;
    }
}