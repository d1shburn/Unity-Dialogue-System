using System;
using System.Collections.Generic;
using UnityEngine;

public class Dialogue
{
    public event Action Started;
    public event Action<DialogueNode> NodeChanged;
    public event Action Completed;

    private readonly int _startNodeIdentifier;
    private readonly List<DialogueNode> _nodes;

    public DialogueNode CurrentNode { get; private set; }

    public Dialogue(DialogueData data)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        _startNodeIdentifier = data.StartNodeIdentifier;
        _nodes = new List<DialogueNode>(data.Nodes);
    }

    public void Start()
    {
        if (TryFindNode(_startNodeIdentifier,
            out DialogueNode startNode) == false)
        {
            Debug.LogError(
                $"The node with identifier {_startNodeIdentifier} was not found");

            Completed?.Invoke();
            return;
        }

        EnterNode(startNode);
        Started?.Invoke();
    }

    public void OnAnswerSelected(int answer)
    {
        if (CurrentNode == null || answer < 0 ||
            answer >= CurrentNode.Answers.Count)
        {
            Debug.LogError("The selected answer does not exist");
            Completed?.Invoke();
            return;
        }

        DialogueAnswer selectedAnswer = CurrentNode.Answers[answer];

        if (TryFindNode(selectedAnswer.NextNodeIdentifier,
            out DialogueNode nextNode) == false)
        {
            Debug.LogError(
                "The next node with identifier " +
                $"{selectedAnswer.NextNodeIdentifier} was not found");

            Completed?.Invoke();
            return;
        }

        EnterNode(nextNode);
    }

    private void EnterNode(DialogueNode node)
    {
        CurrentNode = node;
        NodeChanged?.Invoke(node);
    }

    private bool TryFindNode(int nodeIdentifier, out DialogueNode node)
    {
        node = _nodes.Find(n => n.Identifier == nodeIdentifier);
        return node != null;
    }
}