using Autohand;
using System;
using System.Threading;
using System.Threading.Tasks;
using _Project.Scripts.InteractableObjects.Common;
using PixoVR.Audio;
using PixoVR.Core;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Truck.WheelChocks
{
    public class WheelChock : MonoBehaviour
    {
        [SerializeField] private string _clipWheelChock;

        public bool IsGrabbing { get; private set; } = false;

        public event Action<bool, bool> OnWheelChockReleaseOnArea;
        public event Action OnWheelChockReleaseOnGround;
        public event Action<WheelChock> OnBrokenToGround;

        public bool HasTarget => _currentWheelChockArea != null;
        
        private AudioService _audioService;
        private Grabbable _grabbable;
        private Rigidbody _rigidbody;
        private WheelChockArea _currentWheelChockArea;
        private int _countHandsOnChock;
        private CancellationTokenSource _cancellationTokenSource = new();

        public bool NeedTest;
        
        private void Awake()
        {
            _grabbable = GetComponent<Grabbable>();
            _rigidbody = GetComponent<Rigidbody>();
            FreezeChock();
        }

        private async void Start()
        {
            _audioService = ServiceLocator.Resolve<AudioService>();

            if (NeedTest)
            {
                await Task.Delay(TimeSpan.FromSeconds(10));
                transform.position += Vector3.one;
                _currentWheelChockArea = null;
                UnfreezeChock();
                OnWheelChockReleased(null, null);
            }
        }

        private void OnEnable()
        {
            _grabbable.OnGrabEvent += OnChockGrab;
            _grabbable.OnReleaseEvent += OnWheelChockReleased;
        }

        private void OnDisable()
        {
            _grabbable.OnReleaseEvent -= OnWheelChockReleased;
            _grabbable.OnGrabEvent -= OnChockGrab;
        }
        
        private void OnChockGrab(Hand hand, Grabbable grabbable)
        {
            IsGrabbing = true;
            _countHandsOnChock++;
            
            if(_currentWheelChockArea != null)
                _currentWheelChockArea.RemoveWheelChock();
            
            _currentWheelChockArea = null;
            RecreateToken();
            UnfreezeChock();
        }

        private async void OnWheelChockReleased(Hand hand, Grabbable grabbable)
        {
            if (_countHandsOnChock > 1)
            {
                _countHandsOnChock--;
                return;
            }

            RecreateToken();
            IsGrabbing = false;
            _countHandsOnChock--;

            if (_currentWheelChockArea != null && _currentWheelChockArea.IsAvailable)
            {
                SetChockToArea(_currentWheelChockArea);
                OnWheelChockReleaseOnArea?.Invoke(_currentWheelChockArea.IsCorrect, _currentWheelChockArea.IsNearWheel);
            }
            else
            {
                var token = _cancellationTokenSource.Token;
                await WaitUntilChockDown(token);
                
                if(token.IsCancellationRequested) return;
                
                OnWheelChockReleaseOnGround?.Invoke();
                OnBrokenToGround?.Invoke(this);
            }
        }

        private async Task WaitUntilChockDown(CancellationToken token)
        {
            bool positionUnstable = true;
            bool rotationUnstable = true;

            var previousPosition = transform.position;
            var previousRotation = transform.rotation;

            await Task.Delay(TimeSpan.FromSeconds(0.1f), token);
            
            while (positionUnstable || rotationUnstable)
            {
                if(token.IsCancellationRequested) return;
                
                await Task.Delay(TimeSpan.FromSeconds(0.1f), token);
                positionUnstable = Vector3.Distance(previousPosition, transform.position) > GrabableConstans.ACCURACY;
                rotationUnstable = Quaternion.Angle(previousRotation, transform.rotation) > GrabableConstans.ACCURACY;
                previousPosition = transform.position;
                previousRotation = transform.rotation;
            }
        }

        public void SetChockPosition(Vector3 position, Quaternion rotation)
        {
            RecreateToken();
            transform.position = position;
            transform.rotation = rotation;
            FreezeChock();
        }

        public void PlayChockSound()
        {
            _audioService.PlayFX(_clipWheelChock);
        }

        public void RemoveIntersectWithArea(WheelChockArea wheelChockArea)
        {
            if (_currentWheelChockArea != wheelChockArea) return;

            // if(_currentWheelChockArea.IsAvailable)
            // wheelChockArea.RemoveWheelChock();
            _currentWheelChockArea = null;
        }

        public async void SetIntersectWithArea(WheelChockArea wheelChockArea)
        {
            if (_currentWheelChockArea != null) return;
            
            _currentWheelChockArea = wheelChockArea;

            if (!IsGrabbing)
            {
                if (wheelChockArea.IsAvailable)
                {
                    SetChockToArea(wheelChockArea);
                    OnWheelChockReleaseOnArea?.Invoke(wheelChockArea.IsCorrect, wheelChockArea.IsNearWheel);
                }
                else
                {
                    var token = _cancellationTokenSource.Token;
                    await WaitUntilChockDown(token);
                
                    if(token.IsCancellationRequested) return;
                
                    OnWheelChockReleaseOnGround?.Invoke();
                    OnBrokenToGround?.Invoke(this);
                }
            }
        }

        public void SetChockArea(WheelChockArea wheelChockArea)
        {
            if(_currentWheelChockArea != null && _currentWheelChockArea != wheelChockArea)
                _currentWheelChockArea.RemoveWheelChock();
            
            _currentWheelChockArea = wheelChockArea;
            OnWheelChockReleaseOnArea?.Invoke(wheelChockArea.IsCorrect, wheelChockArea.IsNearWheel);
        }

        private void SetChockToArea(WheelChockArea wheelChockArea)
        {
            _currentWheelChockArea = wheelChockArea;
            wheelChockArea.SetWheelChock(this);
            _audioService.PlayFX(_clipWheelChock);
        }

        private void FreezeChock()
        {
            _rigidbody.constraints = RigidbodyConstraints.FreezeAll;
        }

        private void UnfreezeChock()
        {
            _rigidbody.constraints = RigidbodyConstraints.None;
        }
        
        public void SetGrabbableStatus(bool state)
        {
            _grabbable.enabled = state;
        }

        private void RecreateToken()
        {
            if(!_cancellationTokenSource.IsCancellationRequested)
                _cancellationTokenSource.Cancel();
            
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = new();
        }

        private void OnDestroy()
        {
            RecreateToken();
        }
    }
}