using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PixoVR.Login
{
    public class GetVersion : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI text;

        void Start()
        {
            text = GetComponent<TextMeshProUGUI>();
            text.text = string.Format(text.text, Application.version);
        }
    }
}