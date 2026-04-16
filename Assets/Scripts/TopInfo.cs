using TMPro;
using UnityEngine;

public class TopInfo : MonoBehaviour
{
    [Header("Top Info")]
    [SerializeField] private GameObject _view;
    [SerializeField] private TMP_Text _quizPartyName;
    [SerializeField] private TMP_Text _score;

    private string _name;

    public void Init(QuizParty quizParty)
    {
        _view.SetActive(true);
        _name = quizParty.Name;
    }

    public void UpdateQuizProgression(int progression, int totalQuiz)
    {
        _quizPartyName.text = $"{_name} - {progression}/{totalQuiz}";
    }

    public void UpdateScore(int score)
    {
        _score.text = $"{score}<3";
    }
}
