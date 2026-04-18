using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static QuizText;

public class RoomQuizText : MonoBehaviour
{
    [SerializeField] private QuizRoomController _quizRoomController;
    [SerializeField] private RoomQuizTextPlayers _roomQuizTextPlayers;

    [Header("Quiz Text")]
    [SerializeField] private GameObject _viewQuizText;
    [SerializeField] private TMP_Text _questionQuizText;
    [SerializeField] private TMP_Text _answerQuizText;
    [SerializeField] private TMP_Text _explanationQuizText;

    private List<Quiz_Text_Question> _quizTextQuestion = new List<Quiz_Text_Question>();

    public void SetUpQuiz(QuizText quizText)
    {
        _quizTextQuestion = new List<Quiz_Text_Question>(quizText.questions);
        if (quizText.ShuffleList)
            ShuffleList(_quizTextQuestion);

        _viewQuizText.SetActive(true);
        _roomQuizTextPlayers.DisplayView();

        DrawQuestion();
    }

    public void DrawQuestion()
    {
        if (_quizTextQuestion.Count == 0)
        {
            _quizRoomController.SetUpQuizSelection();
            _viewQuizText.SetActive(false);
            _roomQuizTextPlayers.DisplayView(false);
            return;
        }
        _roomQuizTextPlayers.DisplayAnswer(false); //besoin d'attendre la fin de l'anim ?!
        BindQuestion(_quizTextQuestion[0]);
        _quizTextQuestion.RemoveAt(0);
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
    }

    public void WrongAnswer()
    {
        _roomQuizTextPlayers.DisplayAnswer();
        _quizRoomController.RemoveScore();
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
