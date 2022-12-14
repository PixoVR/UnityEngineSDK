using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace Autohand.Demo
{
    public class XRTeleporterLink : MonoBehaviour
    {
        public Teleporter hand;
        public XRNode role;
        public CommonButton button;

        bool teleporting = false;
        private InputDevice device;
        private List<InputDevice> devices;

        private bool _isTeleportEnable = true;

        private void Start()
        {
            devices = new List<InputDevice>();
        }

        private void FixedUpdate()
        {
            if (!_isTeleportEnable) return;

            InputDevices.GetDevicesAtXRNode(role, devices);
            if (devices.Count > 0)
                device = devices[0];

            if (device != null && device.isValid)
            {
                //Sets hand fingers wrap
                if (device.TryGetFeatureValue(XRHandControllerLink.GetCommonButton(button), out bool teleportButton))
                {
                    if (teleporting && !teleportButton)
                    {
                        hand.Teleport();
                        teleporting = false;
                    }
                    else if (!teleporting && teleportButton)
                    {
                        hand.StartTeleport();
                        teleporting = true;
                    }
                }
            }
        }

        public void EnableTeleport()
        {
            _isTeleportEnable = true;
        }

        public void DisableTeleport()
        {
            _isTeleportEnable = false;

            hand.CancelTeleport();
        }
    }
}
