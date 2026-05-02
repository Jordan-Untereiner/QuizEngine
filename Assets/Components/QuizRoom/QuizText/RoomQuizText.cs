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
    [SerializeField] private GameObject _bottomCorrectWrong;
    [SerializeField] private GameObject _bottomNextQuestion;

    private List<Quiz_Text_Question> _quizTextQuestion = new List<Quiz_Text_Question>();
    private int _questionIndex;
    private int _totalQuestion;

    public void SetUpQuiz(QuizText quizText)
    {
        _quizTextQuestion = new List<Quiz_Text_Question>(quizText.Questions);
        if (quizText.ShuffleList)
            ShuffleList(_quizTextQuestion);

        _questionIndex = 0;
        _totalQuestion = _quizTextQuestion.Count;

        _viewQuizText.SetActive(true);
        _roomQuizTextPlayers.DisplayView();

        _headerPlayers.Bind(quizText);
        _headerPlayers.UpdateProgression(_questionIndex, _totalQuestion);

        DrawQuestion();
    }

    public void DrawQuestion()
    {
        if (_questionIndex >= _totalQuestion)
        {
            _quizRoomController.SetUpQuizSelection(); //retardé pou anim ?
            _viewQuizText.SetActive(false);
            _roomQuizTextPlayers.DisplayView(false);
            _headerPlayers.DisplayView(false);
            return;
        }

        BindQuestion(_quizTextQuestion[_questionIndex]);
        _headerPlayers.UpdateProgression(_questionIndex, _totalQuestion);

        _questionIndex++;

        _bottomCorrectWrong.SetActive(true);
        _bottomNextQuestion.SetActive(false);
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

        _bottomCorrectWrong.SetActive(false);
        _bottomNextQuestion.SetActive(true);
    }

    public void WrongAnswer()
    {
        _roomQuizTextPlayers.DisplayAnswer();
        _roomQuizTextPlayers.AnswerFeedback(false);
        _quizRoomController.UpdateScore(-_quizRoomController.QuizPartySelected.PointPerQuestion);

        _bottomCorrectWrong.SetActive(false);
        _bottomNextQuestion.SetActive(true);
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
