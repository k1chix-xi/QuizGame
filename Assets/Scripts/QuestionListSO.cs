using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestionList", menuName = "Quiz/Question List")]
public class QuestionListSO : ScriptableObject
{
    public Question[] questions;
    public string genre;   // このデータのジャンル名
}

