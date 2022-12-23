using Autohand;
using PixoVR.Audio;
using PixoVR.Core;
using System;
using System.Collections;
using UnityEngine;

public class StarterKey : MonoBehaviour
{
    [SerializeField]
    private GameObject _key;

    [SerializeField]
    private GameObject _starter;

    private Grabbable _keyGrabbable;
    private Rigidbody _keyRigidbody;

    private float _minIgnitionPosition = 40;

    private float _maxIgnitionPosition = 50;

    private float _startEnginePosition = 90;

    private const float _minCorrectStartEngineTime = 3;

    private bool _isEngineCountdownStarted;

    private Coroutine _startEngineCountdownCoroutine;

    private float _startEngineTime;

    private bool _isKeyGrabbed;

    private AudioService _audioService;

    public event Action OnKeyOnOffPosition;

    public event Action OnKeyInIgnitionPosition;

    public event Action<StartEngineType> OnKeyOnStartEnginePosition;

    [SerializeField]
    private KeyPositionPanel _keyPositionPanel;

    private void Awake()
    {
        _keyGrabbable = _key.GetComponent<Grabbable>();
        _keyRigidbody = _key.GetComponent<Rigidbody>();

        _keyRigidbody.isKinematic = true;
    }

    private void Start()
    {
        _audioService = ServiceLocator.Resolve<AudioService>();

        _keyPositionPanel.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        _keyGrabbable.OnGrabEvent += OnKeyGrabbed;
        _keyGrabbable.OnReleaseEvent += OnKeyReleased;
    }

    private void OnDisable()
    {
        _keyGrabbable.OnReleaseEvent -= OnKeyReleased;
        _keyGrabbable.OnGrabEvent -= OnKeyGrabbed;
    }

    private void Update()
    {
        if (!_isKeyGrabbed) return;

        _starter.transform.eulerAngles = _key.transform.eulerAngles;

        if (IsKeyInStartEnginePosition())
        {
            if (_isEngineCountdownStarted) return;

            _isEngineCountdownStarted = true;

            _startEngineCountdownCoroutine = StartCoroutine(StartEngineCountdown());
        }

        else
        {
            StopCountdownEngineCoroutine();
        }
    }

    private void OnKeyReleased(Hand hand, Grabbable grabbable)
    {
        _keyPositionPanel.gameObject.SetActive(false);

        _keyRigidbody.isKinematic = true;

        _isKeyGrabbed = false;

        if (IsKeyInOffPosition())
        {
            OnKeyOnOffPosition();
        }

        if (IsKeyInIgnitionPosition())
        {
            OnKeyInIgnitionPosition?.Invoke();

            Debug.Log("OnIgnition");
        }

        if (IsKeyInStartEnginePosition())
        {
            if (_startEngineTime > _minCorrectStartEngineTime)
            {
                OnKeyOnStartEnginePosition?.Invoke(StartEngineType.Successfully);

                Debug.Log("StartEngineType.Successfully");
            }

            else
            {
                OnKeyOnStartEnginePosition?.Invoke(StartEngineType.Unsuccessfully);

                Debug.Log("StartEngineType.Unsuccessfully");
            }
        }

        StopCountdownEngineCoroutine();
    }

    private bool IsKeyInOffPosition()
    {
        return _key.transform.eulerAngles.z == 0;
    }

    private void StopCountdownEngineCoroutine()
    {
        if (_startEngineCountdownCoroutine != null)
        {
            StopCoroutine(_startEngineCountdownCoroutine);

            _startEngineCountdownCoroutine = null;

            _startEngineTime = 0;

            _isEngineCountdownStarted = false;
        }
    }

    private void OnKeyGrabbed(Hand hand, Grabbable grabbable)
    {
        _keyRigidbody.isKinematic = false;

        _isKeyGrabbed = true;

        _keyPositionPanel.gameObject.SetActive(true);

        // _audioService.PlayFX("grab");
    }

    private bool IsKeyInStartEnginePosition()
    {
        return _key.transform.eulerAngles.z >= _startEnginePosition - 1;
    }

    private bool IsKeyInIgnitionPosition()
    {
        return _key.transform.eulerAngles.z > _minIgnitionPosition
                    && _key.transform.eulerAngles.z < _maxIgnitionPosition;
    }

    private IEnumerator StartEngineCountdown()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);

            _startEngineTime++;

            Debug.Log("StartEngineCountdown. Time  " + _startEngineTime);
        }
    }
}

public enum StartEngineType
{
    Successfully,
    Unsuccessfully
}
