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

        public override void StartTargeting(Hand hand, Grabbable grabbable)
        {
            base.StartTargeting(hand, grabbable);
            if (IsPulling)
            {
                return;
            }

            _highlightOutline.enabled = true;
            _highlightOutline.OutlineColor = _targetingColor;
        }

        public override void StopTargeting(Hand hand, Grabbable grabbable)
        {
            base.StopTargeting(hand, grabbable);
            if (IsPulling)
            {
                return;
            }
            _highlightOutline.enabled = false;
        }
    
        public override void OnTriggerGrab(Hand hand, Grabbable grabbable)
        {
            base.OnTriggerGrab(hand, grabbable);
            _highlightOutline.OutlineColor = _pullingColor;
        }

        public override void OnTriggerReleased(Hand hand, Grabbable grabbable)
        {
           base.OnTriggerReleased(hand, grabbable);
           _highlightOutline.OutlineColor = _targetingColor;
        }
    }
}