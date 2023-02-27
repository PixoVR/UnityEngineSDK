using UnityEngine;

namespace Scripts.UI.UIPositioningSystem
{
    public class MovableUIElement : MonoBehaviour, IMovableUIElement
    {
        [SerializeField] private Transform _rotationAxisTransform;
        [SerializeField] private float _rotationStep;
        
        public void ProcessIntersection()
        {
            transform.RotateAround(_rotationAxisTransform.position, _rotationAxisTransform.up, _rotationStep);
        }
    }
}