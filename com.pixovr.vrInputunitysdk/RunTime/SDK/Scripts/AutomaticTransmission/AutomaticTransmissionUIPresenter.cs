using _Project.Scripts.Helpers;
using UnityEngine;

namespace _Project.Scripts.InteractableObjects.AutomaticTransmission
{
    public class AutomaticTransmissionUIPresenter : MonoBehaviour
    {
        [SerializeField] private RectTransform _selectionTransform;

        [SerializeField] private float _minY;
        [SerializeField] private float _maxY;

        public void SetPosition(float position)
        {
            _selectionTransform.anchoredPosition = new Vector2(0,
                MathHelper.BidirectionalLerpWithZeroCenter(_minY, _maxY, position));
        }
    }
}