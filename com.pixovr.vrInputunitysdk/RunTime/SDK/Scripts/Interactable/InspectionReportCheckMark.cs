using System;
using System.Collections.Generic;
using PixoVR.Event;
using UnityEngine;

namespace PixoVR.Vrinput
{
    public class InspectionReportCheckMark : MonoBehaviour
    {
        public enum CheckMarkState
        {
            None,
            Off,
            On
        }

        public CheckMarkState State;
        public List<ItemsEnum> ItemsList;
        [SerializeField] private GameObject _checkMark;

        private void Awake()
        {
            _checkMark.SetActive(State == CheckMarkState.On);
        }

        public void SetState(CheckMarkState state)
        {
            _checkMark.SetActive(state == CheckMarkState.On);
            State = state;
        }
    }
}