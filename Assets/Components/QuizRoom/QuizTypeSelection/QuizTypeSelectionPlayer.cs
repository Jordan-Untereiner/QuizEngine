using UnityEngine;

public class QuizTypeSelectionPlayer : MonoBehaviour
{
    [Header("Quiz Type Selection Player")]
    [SerializeField] private GameObject _view;
    [SerializeField] private Transform _quizTypeContent;
    [SerializeField] private QuizTypeElement _quizTypeElement;

    public void DisplayView(bool display = true)
    {
        _view.SetActive(display);
    }

    public void BindQuiz(QuizBase quizBase)
    {
        foreach (Transform child in _quizTypeContent)
        {
            Destroy(child.gameObject);
        }

        QuizTypeElement newQuizTypeElement = Instantiate(_quizTypeElement, _quizTypeContent);
        newQuizTypeElement.BindPlayer(quizBase);
    }
}
