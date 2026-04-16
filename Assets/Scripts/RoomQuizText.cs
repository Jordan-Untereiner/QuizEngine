using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static QuizText;

public class RoomQuizText : MonoBehaviour
{
    [SerializeField] private QuizRoomController _quizRoomController;

    [Header ("Quiz Text")]
    [SerializeField] private GameObject _viewQuizText;
    [SerializeField] private TMP_Text _questionQuizText;
    [SerializeField] private TMP_Text _answerQuizText;
    [SerializeField] private TMP_Text _explanationQuizText;

    private List<Quiz_Text_Question> _quizTextQuestion = new List<Quiz_Text_Question>();
    
    public void SetUpQuiz(QuizBase quizBase)
    {
        switch (quizBase)
        {
            case QuizText quizText:
                SetUpQuizText(quizText);
                break;
        }
    }

    private void SetUpQuizText(QuizText quizText)
    {
        _quizTextQuestion = new List<Quiz_Text_Question>(quizText.questions);

        if (quizText.ShuffleList)
            ShuffleList(_quizTextQuestion);

        _viewQuizText.SetActive(true);
        DrawQuestion();
    }

    private void DrawQuestion()
    {
        if(_quizTextQuestion.Count == 0)
        {
            _quizRoomController.SetUpQuizSelection();
            _viewQuizText.SetActive(false);
            return;
        }

        BindQuestion(_quizTextQuestion[0]);
        _quizTextQuestion.RemoveAt(0);
    }

    private void BindQuestion(Quiz_Text_Question question)
    {
        _questionQuizText.text = question.Question;
        _answerQuizText.text = question.Answer;
        _explanationQuizText.text = question.Explanation;
    }

    public void CorrectAnswer()
    {
        DrawQuestion();
    }

    public void WrongAnswer()
    {
        DrawQuestion();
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
