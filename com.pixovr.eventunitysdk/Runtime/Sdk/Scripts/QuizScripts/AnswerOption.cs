using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PicoVR.Vrinput
{
    public class AnswerOption : MonoBehaviour
    {
        // [SerializeField] private TMP_Text answerOption;
        [SerializeField] private Toggle toggle;
        [SerializeField] private bool isAnswerCorrect;

        public void SetText(string option)
        {
            // answerOption.text = option;
        }
    }
}