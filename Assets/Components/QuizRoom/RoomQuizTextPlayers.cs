using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static QuizText;

public class RoomQuizTextPlayers : MonoBehaviour
{
    [Header("Quiz Text")]
    [SerializeField] private GameObject _view;
    [SerializeField] private TMP_Text _questionQuizText;
    [SerializeField] private TMP_Text _answerQuizText;
    [SerializeField] private GameObject _answerParent;

    public void DisplayView(bool display = true)
    {
        _view.SetActive(display);
        //Anim intro

    }

    public void BindQuestion(Quiz_Text_Question question)
    {
        _questionQuizText.text = question.Question;
        _answerQuizText.text = question.Answer;
    }

    public void DisplayAnswer(bool display = true)
    {
        //anim if true and if false
        _answerParent.SetActive(display);
    }
}
