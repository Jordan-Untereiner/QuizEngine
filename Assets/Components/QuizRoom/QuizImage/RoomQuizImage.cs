using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static QuizImage;
using static QuizText;

public class RoomQuizImage : MonoBehaviour
{
    [SerializeField] private QuizRoomController _quizRoomController;
    [SerializeField] private RoomQuizImagePlayers _roomQuizImagePlayers;
    [SerializeField] private HeaderPlayers _headerPlayers;

    [Header("Quiz Text")]
    [SerializeField] private GameObject _viewQuizImage;
    [SerializeField] private Image _imageQuizImage;
    [SerializeField] private TMP_Text _questionQuizImage;
    [SerializeField] private TMP_Text _answerQuizImage;
    [SerializeField] private TMP_Text _explanationQuizImage;
    [SerializeField] private GameObject _bottomCorrectWrong;
    [SerializeField] private GameObject _bottomNextQuestion;

    private List<Quiz_Image_Question> _quizImageQuestion = new List<Quiz_Image_Question>();
    private int _questionIndex;
    private int _totalQuestion;

    public void SetUpQuiz(QuizImage quizImage)
    {
        _quizImageQuestion = new List<Quiz_Image_Question>(quizImage.Questions);
        if (quizImage.ShuffleList)
            ShuffleList(_quizImageQuestion);

        _questionIndex = 0;
        _totalQuestion = _quizImageQuestion.Count;

        _viewQuizImage.SetActive(true);
        _roomQuizImagePlayers.DisplayView();

        _headerPlayers.Bind(quizImage);
        _headerPlayers.UpdateProgression(_questionIndex, _totalQuestion);

        DrawQuestion();
    }

    public void DrawQuestion()
    {
        if (_questionIndex >= _totalQuestion)
        {
            _quizRoomController.SetUpQuizSelection(); //retardé pou anim ?
            _viewQuizImage.SetActive(false);
            _roomQuizImagePlayers.DisplayView(false);
            _headerPlayers.DisplayView(false);
            return;
        }

        BindQuestion(_quizImageQuestion[_questionIndex]);
        _headerPlayers.UpdateProgression(_questionIndex, _totalQuestion);

        _questionIndex++;

        _bottomCorrectWrong.SetActive(true);
        _bottomNextQuestion.SetActive(false);
    }

    private void BindQuestion(Quiz_Image_Question question)
    {
        _imageQuizImage.sprite = question.SpriteQuestion;
        _questionQuizImage.text = question.Question;
        _answerQuizImage.text = question.Answer;
        _explanationQuizImage.text = question.Explanation;

        _roomQuizImagePlayers.BindQuestion(question);
    }

    public void CorrectAnswer()
    {
        _roomQuizImagePlayers.DisplayAnswer();
        _roomQuizImagePlayers.AnswerFeedback(true);

        _bottomCorrectWrong.SetActive(false);
        _bottomNextQuestion.SetActive(true);
    }

    public void WrongAnswer()
    {
        //_roomQuizTextPlayers.DisplayAnswer();
        //_roomQuizTextPlayers.AnswerFeedback(false);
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
