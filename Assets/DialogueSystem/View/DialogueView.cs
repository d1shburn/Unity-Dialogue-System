using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueView : MonoBehaviour
{
    [SerializeField] private GameObject _dialoguePanel;
    [SerializeField] private Image _speakerPortrait;
    [SerializeField] private TextMeshProUGUI _replicaText;
    [SerializeField] private Transform _answersContainer;
    [SerializeField] private Button _answerButtonPrefab;

    public void Show() =>
        _dialoguePanel.SetActive(true);

    public void Hide() =>
        _dialoguePanel.SetActive(false);

    public void DisplayNode(DialogueNode node, System.Action<int> onAnswerSelected)
    {
        ClearAnswers();

        _speakerPortrait.sprite = node.Speaker;
        _replicaText.text = node.Replica;

        for (int i = 0; i < node.Answers.Count; i++)
            CreateAnswerButton(node.Answers[i], i, onAnswerSelected);
    }

    private void CreateAnswerButton(DialogueAnswer answer, int answerIndex, System.Action<int> onAnswerSelected)
    {
        Button button = Instantiate(_answerButtonPrefab, _answersContainer);
        button.GetComponentInChildren<TextMeshProUGUI>().text = answer.Text;
        button.onClick.AddListener(() => onAnswerSelected?.Invoke(answerIndex));
    }

    private void ClearAnswers()
    {
        foreach (Transform child in _answersContainer)
            Destroy(child.gameObject);
    }
}