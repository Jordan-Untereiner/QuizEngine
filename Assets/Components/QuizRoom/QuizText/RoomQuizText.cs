using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static QuizText;

public class RoomQuizText : MonoBehaviour
{
    [SerializeField] private QuizRoomController _quizRoomController;
    [SerializeField] private RoomQuizTextPlayers _roomQuizTextPlayers;
    [SerializeField] private HeaderPlayers _headerPlayers;

    [Header("Quiz Text")]
    [SerializeField] private GameObject _viewQuizText;
    [SerializeField] private TMP_Text _questionQuizText;
    [SerializeField] private TMP_Text _answerQuizText;
    [SerializeField] private TMP_Text _explanationQuizText;

    private List<Quiz_Text_Question> _quizTextQuestion = new List<Quiz_Text_Question>();
    private int _totalQuestion;

    public void SetUpQuiz(QuizText quizText)
    {
        _quizTextQuestion = new List<Quiz_Text_Question>(quizText.Questions);
        if (quizText.ShuffleList)
            ShuffleList(_quizTextQuestion);

        _viewQuizText.SetActive(true);
        _roomQuizTextPlayers.DisplayView();

        _totalQuestion = _quizTextQuestion.Count;
        _headerPlayers.Bind(quizText);
        _headerPlayers.UpdateProgression(1, _totalQuestion);

        DrawQuestion();
    }

    public void DrawQuestion()
    {
        if (_quizTextQuestion.Count == 0)
        {
            _quizRoomController.SetUpQuizSelection(); //retardé pou anim ?
            _viewQuizText.SetActive(false);
            _roomQuizTextPlayers.DisplayView(false);
            _headerPlayers.DisplayView(false);
            return;
        }

        if (_quizTextQuestion.Count != _totalQuestion)
        {
            _roomQuizTextPlayers.DisplayAnswer(false);
        }

        BindQuestion(_quizTextQuestion[0]);
        _quizTextQuestion.RemoveAt(0);
        _headerPlayers.UpdateProgression(_totalQuestion - _quizTextQuestion.Count, _totalQuestion);
    }

    private void BindQuestion(Quiz_Text_Question question)
    {
        _questionQuizText.text = question.Question;
        _answerQuizText.text = question.Answer;
        _explanationQuizText.text = question.Explanation;

        _roomQuizTextPlayers.BindQuestion(question);
    }

    public void CorrectAnswer()
    {
        _roomQuizTextPlayers.DisplayAnswer();
        _roomQuizTextPlayers.AnswerFeedback(true);
    }

    public void WrongAnswer()
    {
        _roomQuizTextPlayers.DisplayAnswer();
        _roomQuizTextPlayers.AnswerFeedback(false);
        _quizRoomController.UpdateScore();
    }


    #region Utils
    public void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);

            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
    #endregion
}
