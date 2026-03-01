using System;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NPCTalkSO", menuName = "Scriptable Objects/NPCTalkSO")]
public class NPCTalkSO : ScriptableObject
{
    [SerializeField] public string title;
    [SerializeField] public List<string> dialogue;
    [SerializeField] public float time;
    [SerializeField] public float flipTime;
}
