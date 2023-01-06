using _Project.Scripts.Helpers;
using TMPro;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects
{
    public class ManualTransmissionUIPresenter : MonoBehaviour
    {
        [SerializeField] private RectTransform _selectionTransform;

        [SerializeField] private float _minX;
        [SerializeField] private float _minY;
        [SerializeField] private float _maxX;
        [SerializeField] private float _maxY;

        public void SetPosition(Vector2 position)
        {
            _selectionTransform.anchoredPosition = new Vector2(
                MathHelper.BidirectionalLerpWithZeroCenter(_minX, _maxX, position.x),
                MathHelper.BidirectionalLerpWithZeroCenter(_minY, _maxY, position.y));
        }
    }
}