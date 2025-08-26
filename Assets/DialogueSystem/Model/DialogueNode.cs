using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueNode
{
    [SerializeField] private int _identifier;
    [SerializeField] private Sprite _speaker;
    [SerializeField, TextArea] private string _replica;
    [SerializeField] private List<DialogueAnswer> _answers;

    public int Identifier => _identifier;

    public Sprite Speaker => _speaker;

    public string Replica => _replica;

    public IReadOnlyList<DialogueAnswer> Answers => _answers.AsReadOnly();
}