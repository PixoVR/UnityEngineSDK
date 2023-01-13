using UnityEngine;

namespace PixoVR.Vrinput
{
    public class LineJointHandler : MonoBehaviour
    {
        [Tooltip("For objects slightly off center. " +
                 "\nThe minimum abs value required to return a value nonzero value\n " +
                 "- if playRange is 0.1, you have to move the gadget 10% to get a result")]
        public float playRange = 0.025f;
        
        private ConfigurableJoint _joint;
        private Vector3 _axisPos;
        private float _value;
        private Vector3 _limitAxis;

        private void Start(){
            _joint = GetComponent<ConfigurableJoint>();
            _limitAxis = new Vector3(
                _joint.xMotion == ConfigurableJointMotion.Locked ? 0 : 1, 
                _joint.yMotion == ConfigurableJointMotion.Locked ? 0 : 1, 
                _joint.zMotion == ConfigurableJointMotion.Locked ? 0 : 1);
            
            _axisPos = Vector3.Scale(transform.localPosition, _limitAxis);
        }

        /// <summary>Returns a -1 to 1 value that represents the point of the slider</summary>
        public float GetValue() {
            bool positive = true;
            var currPos = Vector3.Scale(transform.localPosition, _limitAxis);
            if(_axisPos.x < currPos.x || _axisPos.y < currPos.y || _axisPos.z < currPos.z)
                positive = false;

            _value = Vector3.Distance(_axisPos, currPos)/_joint.linearLimit.limit;

            if(!positive) _value *= -1;

            if (Mathf.Abs(_value) < playRange)
                _value = 0;
            return Mathf.Clamp(_value, -1f, 1f);
        }

        public ConfigurableJoint GetJoint() => _joint;

        // public void SetValue(float value)
        // {
        //     var neededValue = value 
        //     var distance = value * _joint.linearLimit.limit;
        //     var currPos = Vector3.Scale(transform.localPosition, _limitAxis);
        //     var unscaledValue =  
        //     transform.localPosition = 
        //     
        //     bool positive = true;
        //     //var currPos = Vector3.Scale(transform.localPosition, _limitAxis);
        //     if(_axisPos.x < currPos.x || _axisPos.y < currPos.y || _axisPos.z < currPos.z)
        //         positive = false;
        //
        //     if(invertValue)
        //         positive = !positive;
        //
        //     _value = Vector3.Distance(_axisPos, currPos)/_joint.linearLimit.limit;
        //
        //     if(!positive) _value *= -1;
        //
        //     if (Mathf.Abs(_value) < playRange)
        //         _value = 0;
        //     return Mathf.Clamp(_value, -1f, 1f);
        // }
    }
}