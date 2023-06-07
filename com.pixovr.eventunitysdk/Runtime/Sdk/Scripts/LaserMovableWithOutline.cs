using Autohand;
using JJKeller;
using UnityEngine;

namespace PixoVR.Event
{
    public class LaserMovableWithOutline : LaserMovable
    {
        [SerializeField] private Outline _highlightOutline;
        [SerializeField] private Color _targetingColor;
        [SerializeField] private Color _pullingColor;

        public override void Awake()
        {
            base.Awake();
            _highlightOutline.enabled = false;
        }

        public override void StartTargeting()
        {
            base.StartTargeting();
            _highlightOutline.enabled = true;
            _highlightOutline.OutlineColor = _targetingColor;
        }

        public override void StopTargeting()
        {
            base.StopTargeting();
            _highlightOutline.enabled = false;
        }
    
        public override void OnTriggerGrab(Hand hand, Grabbable grabbable)
        {
            base.OnTriggerGrab(hand, grabbable);
            if (IsPulling)
            {
                _highlightOutline.OutlineColor = _pullingColor;
            }
        }

        public override void OnTriggerReleased(Hand hand, Grabbable grabbable)
        {
           base.OnTriggerReleased(hand, grabbable);
           _highlightOutline.OutlineColor = _targetingColor;
        }
    }
}