using PicoVR.Fade;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixoVR.Core.Examples
{
    public class FadeTest : MonoBehaviour
    {
        [SerializeField]
        int state;
        private FadeSerice fadeSerice;
        // Start is called before the first frame update
        void Start()
        {
            fadeSerice = ServiceLocator.Resolve<FadeSerice>();
        }

        // Update is called once per frame
        void Update()
        {
            switch (state)
            {
                case 1:
                    fadeSerice.FadeIn(()=> { Debug.Log("fadein"); });
                    state = 0;
                    break;
                case 2:
                    fadeSerice.FadeOut(()=>{ Debug.Log("fadeout"); });
                    state = 0;
                    break;
                default:
                    break;
            }
        }
    }
}
