using UnityEngine;


public class KeyPositionPanel : MonoBehaviour
{
    [SerializeField]
    private KeyAngleIndicator[] _keyAngleIndicators;

    private KeyAngleIndicator _currentAngleIndicator;

    private Color orangeColor = new Color(0.2F, 0.3F, 0.4F);

    private void Start()
    {
        _currentAngleIndicator = _keyAngleIndicators[0];
    }

    public void ShowOffPositionIndicator()
    {
        _currentAngleIndicator.SetIndicatorColor(Color.white);

        _currentAngleIndicator = _keyAngleIndicators[0];

        _currentAngleIndicator.SetIndicatorColor(orangeColor);
    }

    public void ShowIgnitionPositionIndicator()
    {
        _currentAngleIndicator.SetIndicatorColor(Color.white);

        _currentAngleIndicator = _keyAngleIndicators[1];

        _currentAngleIndicator.SetIndicatorColor(orangeColor);
    }

    public void ShowStartEnginePositionIndicator()
    {
        _currentAngleIndicator.SetIndicatorColor(Color.white);

        _currentAngleIndicator = _keyAngleIndicators[2];

        _currentAngleIndicator.SetIndicatorColor(orangeColor);
    }
}
