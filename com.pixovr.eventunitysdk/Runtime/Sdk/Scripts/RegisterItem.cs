using System;
using PixoVR.Core;
using UnityEngine;

namespace PicoVR.Event
{
    public class RegisterItem : MonoBehaviour
    {
        [SerializeField] 
        public ItemsEnum _item;

        private void Awake()
        {
            EventBetter.Raise(new ItemInformation()
            {
                item = _item, GameObject = this.gameObject
            });
        }


    }

    [Serializable]
    public class ItemInformation
    {
        public ItemsEnum item;
        public GameObject GameObject;
    }
}
