using System;
using UnityEngine;

[Serializable]
public class DialogueAnswer
{
    [SerializeField, TextArea] private string _text;
    [SerializeField] private int _nextNodeIdentifier;

    public string Text => _text;

    public int NextNodeIdentifier => _nextNodeIdentifier;
}