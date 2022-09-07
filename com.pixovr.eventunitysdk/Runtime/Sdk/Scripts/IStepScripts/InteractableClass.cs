using UnityEngine;

namespace PixoVR.Event
{
    [RequireComponent(typeof(RegisterItem))]
    public abstract class InteractableClass : MonoBehaviour //add interface
    {

        protected ItemsEnum _name;
        [SerializeField]
        protected GameObject[] model;
        protected void Awake()
        {
            Register();
        }
        public void Register()
        {
            _name = GetComponent<RegisterItem>().itemId;
           
        }
        public virtual void Interactive(bool state)
        {
            foreach (var item in model)
            {
                item.SetActive(state);
            }
        }
        public virtual void Highlight(bool state)
        {
            int layer = LayerMask.NameToLayer("Outline");
            if (state == false)
            {
                layer = 0;
            }
            foreach (var item in model)
            {
                item.layer = layer;
            }
        }

        public virtual void PlayForwardAnimation(bool forward = true)
        {
        }

        public virtual void Execute()
        { 
        }
    }
}
