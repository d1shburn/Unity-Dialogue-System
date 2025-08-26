using System;

public class DialoguePresenter
{
    private readonly DialogueView _view;
    private readonly Dialogue _model;

    public DialoguePresenter(DialogueView view, Dialogue model)
    {
        _view = view;
        _model = model;

        try
        {
            ValidateNullableDependencies();
        }
        catch (Exception e)
        {
            throw e;
        }

        SubscribeToModelEvents();
    }

    private void ValidateNullableDependencies()
    {
        if (_view == null)
            throw new InvalidOperationException();

        if (_model == null)
            throw new InvalidOperationException();
    }

    private void SubscribeToModelEvents()
    {
        _model.Started += OnStarted;
        _model.NodeChanged += OnNodeChanged;
        _model.Completed += OnCompleted;
    }

    private void UnsubscribeFromModelEvents()
    {
        _model.Started -= OnStarted;
        _model.NodeChanged -= OnNodeChanged;
        _model.Completed -= OnCompleted;
    }

    private void OnStarted() =>
        _view.Show();

    private void OnNodeChanged(DialogueNode node) =>
        _view.DisplayNode(node, _model.OnAnswerSelected);

    private void OnCompleted()
    {
        _view.Hide();

        UnsubscribeFromModelEvents();
    }

    public void StartDialogue() =>
        _model.Start();
}