using Autohand;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public abstract class Pedal : MonoBehaviour
    {
        private DistanceGrabbable _distanceGrabbable;

        [SerializeField]
        protected PedalActionsPanel _pedalActionPanel;

        [SerializeReference]
        protected int _pushInAngle;

        private void Awake()
        {
            _distanceGrabbable = GetComponent<DistanceGrabbable>();
        }

        private void OnEnable()
        {
            _distanceGrabbable.OnPull.AddListener(OnPedalPulled);
        }

        private void OnDisable()
        {
            _distanceGrabbable.OnPull.RemoveListener(OnPedalPulled);
        }

        public virtual void OnPedalPulled(Hand hand, Grabbable grabbable)
        {
            _pedalActionPanel.gameObject.SetActive(false);
        }
    }
}
