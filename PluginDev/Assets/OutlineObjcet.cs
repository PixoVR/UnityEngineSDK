using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OutlineObjcet : MonoBehaviour
{
    [SerializeField]
    GameObject target;
    // Start is called before the first frame update
    public void SetOutline(bool state)
    {
        if (state)
        {
            target.layer = 27;
        }
        else
        {
            target.layer = 0;
        }
    }
}
