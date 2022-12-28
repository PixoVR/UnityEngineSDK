using UnityEngine;

namespace _Project.Scripts.Helpers
{
    public static class MathHelper
    {
        public static float BidirectionalLerpWithZeroCenter(float minValue, float maxValue, float value)
        {
            return value > 0 ? Mathf.Lerp(0, maxValue, value) 
                : Mathf.Lerp(0, Mathf.Abs(minValue), Mathf.Abs(value)) * -1f;
        }
    }
}