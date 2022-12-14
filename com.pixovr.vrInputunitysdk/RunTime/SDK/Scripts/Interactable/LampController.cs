using System.Collections;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class LampController : InteractableClass
    {
        public bool turnOnOffStatus;

        [SerializeField] private InteractableClass lamp;
        [SerializeField] private InteractableClass bulb;
        [SerializeField] private InteractableClass bulbAnimation;
        [SerializeField] private InteractableClass lampAngle;

        [SerializeField] private GameObject[] bulbObjectsNormal;
        [SerializeField] private GameObject[] bulbObjectsBroken;

        [SerializeField] private PossibleBrokenParam possibleBrokenParam;

        [SerializeField] private Vector3 angle;

        [SerializeField] private float blinkingDelay;

        [SerializeField] private Color correctColor;
        [SerializeField] private Color incorrectColor;


        public override void Interactive(bool state)
        {
            IsActive = state;
            TurnOnOffObject();
        }

        public override void TurnOnOffState(bool state)
        {
            turnOnOffStatus = state;
            TurnOnOffObject();
        }


        public void TurnOnOffObject()
        {
            if (turnOnOffStatus)
            {
                SetAllParams(IsBroken, bulb.IsBroken);
            }
            else
            {
                foreach (var obj in bulbObjectsNormal)
                {
                    obj.SetActive(false);
                }

                foreach (var obj in bulbObjectsBroken)
                {
                    obj.SetActive(false);
                }
            }
        }

        public void SetAnchorForLamp()
        {
        }

        private void SetAllParams(bool isLampBroken, bool isBulbBroken)
        {
            foreach (var obj in bulbObjectsNormal)
            {
                obj.SetActive(!isBulbBroken);
            }

            foreach (var obj in bulbObjectsBroken)
            {
                obj.SetActive(isBulbBroken);
            }

            if (isLampBroken)
            {
                switch (possibleBrokenParam)
                {
                    case PossibleBrokenParam.ANIMATION:
                        StartCoroutine(Blinking(0.1f));
                        break;
                    case PossibleBrokenParam.ANGLE:
            
                        break;
                    default:
                        break;
                }
            }
        }

        IEnumerator Blinking(float time)
        {
            yield return new WaitForSeconds(time);

            // model.enabled = !image.enabled;
        }

        public void ChangeAngle()
        {
            if (IsBroken)
            {
                this.transform.Rotate(25f, 0f, 0f, Space.World);
            }
            else
            {
                this.transform.Rotate(0f, 0f, 0f, Space.World);
            }
        }
    }

    public enum PossibleBrokenParam
    {
        NONE = 0,
        ANIMATION = 1,
        ANGLE = 2
    }
}