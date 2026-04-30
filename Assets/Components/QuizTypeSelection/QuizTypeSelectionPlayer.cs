using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuizTypeSelectionPlayer : MonoBehaviour
{
    [Header("Quiz Type Selection Player")]
    [SerializeField] private GameObject _view;
    [SerializeField] private Transform _quizTypeContent;
    [SerializeField] private QuizTypeElement _quizTypeElement;
    [SerializeField] private HorizontalLayoutGroup _horizontalLayoutGroup;

    private List<QuizTypeElement> _quizTypeElementList = new List<QuizTypeElement>();
    public List<QuizTypeElement> QuizTypeElementList
    {
        get { return _quizTypeElementList; }
    }

    public void DisplayView(bool display = true)
    {
        _view.SetActive(display);

        if (!display)
        {
            _quizTypeElementList.Clear();

            foreach (Transform child in _quizTypeContent)
            {
                Destroy(child.gameObject);
            }
        }
        else
        {
            _horizontalLayoutGroup.enabled = true;
        }
    }

    public void BindQuiz(QuizBase quizBase, int index)
    {
        QuizTypeElement newQuizTypeElement = Instantiate(_quizTypeElement, _quizTypeContent);
        newQuizTypeElement.BindPlayer(quizBase, index);

        _quizTypeElementList.Add(newQuizTypeElement);
    }

    public void SelectQuizAnim(int selectedIndex)
    {
        _horizontalLayoutGroup.enabled = false;

        foreach (QuizTypeElement quiz in _quizTypeElementList)
        {
            if(quiz.QuizIndex != selectedIndex)
            {
                quiz.HideQuizAnim();
            }
            else
            {
                quiz.StartQuizAnim();
            }
        }
    }
}
