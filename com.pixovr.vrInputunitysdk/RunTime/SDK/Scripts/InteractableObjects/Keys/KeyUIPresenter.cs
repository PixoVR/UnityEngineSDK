using UnityEngine;

namespace _Project.Scripts.InteractableObjects.Keys
{
    public class KeyUIPresenter : MonoBehaviour
    {
        [SerializeField] private RectTransform _selectionTransform;

        [SerializeField] private Vector2 _startPosition;
        [SerializeField] private Vector2 _centerPosition;

        private Vector2 _rotationVector;
        private const float MAX_ANGEL = 90;

        private void Start()
        {
            _rotationVector = _startPosition - _centerPosition;
        }

        public void SetAngel(float ratio)
        {
            var angel = Mathf.Lerp(0, MAX_ANGEL, Mathf.Abs(ratio));
            var x = _centerPosition.x + _rotationVector.magnitude * Mathf.Sin(angel * Mathf.Deg2Rad);
            var y = _centerPosition.y + _rotationVector.magnitude * Mathf.Cos(angel * Mathf.Deg2Rad);
            _selectionTransform.anchoredPosition = new Vector2(x, y);
            
        }
        
        public void SetActive(bool isActive)
        {
            gameObject.SetActive(isActive);
        }
    }
}