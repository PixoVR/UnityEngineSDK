using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using PixoVR.Event;
using TMPro;
using UnityEngine;

public struct BreakdownDebugInfo
{
    public ItemsEnum ItemEnum;
    public int BreakdownPercent;

    public BreakdownDebugInfo(ItemsEnum item, int value)
    {
        ItemEnum = item;
        BreakdownPercent = value;
    }
}

public class BreakdownDebug : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    
    private List<BreakdownDebugInfo> _allBreakdowns = new List<BreakdownDebugInfo>();
    private QuizData _quizData;
    public void SetQuizData(QuizData data)
    {
        _quizData = data;
        UpdateDebugUI();
    }

    public void AddBreakdownsInfo(StepFunction function)
    {
        List<BreakdownDebugInfo> listGameObjects = new List<BreakdownDebugInfo>();

        var stringsOfPercent = function.value.Split(new char[] { '#' });
        bool isOneForAll = stringsOfPercent.Length < function.itemsForAction.Count;


        for(int i = 0; i < function.itemsForAction.Count; i++)
        {
            int percents = isOneForAll ? int.Parse(stringsOfPercent[0]) : int.Parse(stringsOfPercent[i]);
            listGameObjects.Add(new BreakdownDebugInfo(function.itemsForAction[i], percents));
        }
        
        _allBreakdowns.AddRange(listGameObjects);
        UpdateDebugUI();
    }

    private void UpdateDebugUI()
    {
        StringBuilder stringBuilder = new StringBuilder();
        foreach (var quiz in _quizData.ListOfQuizzes)
        {
            foreach (var question in quiz.Questions)
            {
                int index = _allBreakdowns.FindIndex(x => x.ItemEnum == question.BreakableObjectID);
                if (index != -1)
                {
                    stringBuilder.AppendLine($"{question.BreakableObjectID} -------> {_allBreakdowns[index].BreakdownPercent}");
                }
                else
                {
                    stringBuilder.AppendLine($"{question.BreakableObjectID} -------> NONE");
                }
            }
        }

        Debug.Log($"BreakdownDebug data {stringBuilder}");
       // _text.text = stringBuilder.ToString();
    }
}
