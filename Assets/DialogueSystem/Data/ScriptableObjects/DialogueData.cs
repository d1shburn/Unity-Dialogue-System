using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue",
                menuName = "Dialogue System/Dialogue")]
public class DialogueData : ScriptableObject
{
    [SerializeField] private int _identifier;
    [SerializeField] private int _startNodeIdentifier;
    [SerializeField] private List<DialogueNode> _nodes;

    public int Identifier => _identifier;

    public int StartNodeIdentifier => _startNodeIdentifier;

    public IReadOnlyList<DialogueNode> Nodes => _nodes.AsReadOnly();

    public bool TryGetNode(int nodeIdentifier, out DialogueNode node)
    {
        node = _nodes.Find(n => n.Identifier == nodeIdentifier);
        return node != null;
    }

    private void OnValidate()
    {
        try
        {
            ValidateNodesList();
            ValidateStartNode();
            ValidateUniqueIdentifiers();
            ValidateNextNode();
        }
        catch (Exception e)
        {
            throw e;
        }
    }

    private void ValidateNodesList()
    {
        if (_nodes == null)
            throw new InvalidDataException(
                "The list with nodes cannot be null");
    }

    private void ValidateStartNode()
    {
        if (_nodes.Count == 0)
        {
            _startNodeIdentifier = -1;
            return;
        }

        if (TryGetNode(_startNodeIdentifier, out _) == false)
        {
            _startNodeIdentifier = _nodes[0].Identifier;

            throw new InvalidOperationException(
                $"The start node was not set.{Environment.NewLine}" +
                $"It is automatically set to {_startNodeIdentifier}");
        }
    }

    private void ValidateUniqueIdentifiers()
    {
        var duplicateGroups = _nodes
            .GroupBy(n => n.Identifier)
            .Where(g => g.Count() > 1)
            .ToList();

        if (duplicateGroups.Count > 0)
        {
            var errorMessage = "Duplicate node IDs found:";

            foreach (var group in duplicateGroups)
            {
                var nodePosition = group.Select(node =>
                    _nodes.IndexOf(node).ToString()).ToList();

                errorMessage += $"{Environment.NewLine}ID {group.Key} " +
                                $"appears {group.Count()} times" +
                                $"{Environment.NewLine}At indices: " +
                                $"{string.Join(", ", nodePosition)}";
            }

            throw new InvalidDataException(errorMessage);
        }
    }

    private void ValidateNextNode()
    {
        foreach (var node in _nodes)
        {
            foreach (var answer in node.Answers)
            {
                if (answer.NextNodeIdentifier != -1 &&
                    TryGetNode(answer.NextNodeIdentifier, out _) == false)
                {
                    throw new InvalidDataException(
                        $"Node {node.Identifier} " +
                        $"links to missing node {answer.NextNodeIdentifier}");
                }
            }
        }
    }
}