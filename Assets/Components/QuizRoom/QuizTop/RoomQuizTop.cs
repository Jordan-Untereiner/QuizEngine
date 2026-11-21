using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class RoomQuizTop : MonoBehaviour
{
    [SerializeField] private QuizRoomController _quizRoomController;
    [SerializeField] private QuizTopPlayers _quizTopPlayers;
    [SerializeField] private HeaderPlayers _headerPlayers;

    [Header("Quiz Top")]
    [SerializeField] private GameObject _viewQuizTop;
    [SerializeField] private TMP_Text _questionQuizTop;
    [SerializeField] private RectTransform _questionContentTop10;
    [SerializeField] private RectTransform _questionContentTopX;
    [SerializeField] private QuizTopElement _quizTopElement;
    [SerializeField] private TMP_Text _errorText;
    [SerializeField] private GameObject _bottomError;
    [SerializeField] private GameObject _bottomEndQuiz;

    private RectTransform _content;
    private int _remainingError;
    private int _totalAnswers;
    private int _answerFinded = 0;
    private List<QuizTopElement> _quizTopElements = new List<QuizTopElement>();

    public void SetUpQuiz(QuizTop quizTop)
    {
        _questionQuizTop.text = quizTop.Question;
        _remainingError = quizTop.MaxError;
        _totalAnswers = quizTop.Choices.Count;

        _content = quizTop.Choices.Count > 10 ? _questionContentTopX : _questionContentTop10;

        UpdateErrorText();
        _viewQuizTop.SetActive(true);

        _headerPlayers.Bind(quizTop);
        _headerPlayers.UpdateProgression(_answerFinded - 1, _totalAnswers);
        _quizTopPlayers.UpdateLifePointsText(-(_totalAnswers - _answerFinded));

        Reset();
        SetChoice(quizTop);

        _quizTopPlayers.DisplayView();
        _quizTopPlayers.SetChoice(quizTop);

        _bottomError.SetActive(true);
        _bottomEndQuiz.SetActive(false);
    }

    private void Reset()
    {
        _answerFinded = 0;
        _quizTopElements.ForEach(element => Destroy(element.gameObject));
        _quizTopElements.Clear();
    }

    private void SetChoice(QuizTop quizTop)
    {
        foreach (string answer in quizTop.Choices)
        {
            QuizTopElement newQuizTopElement = Instantiate(_quizTopElement, _content);
            newQuizTopElement.SetAnswer(answer, quizTop.Choices.IndexOf(answer));

            newQuizTopElement.Button.onClick.AddListener(() => CorrectAnswer(newQuizTopElement.Index));

            _quizTopElements.Add(newQuizTopElement);
        }

        StartCoroutine(DisplayAnim());
    }

    IEnumerator DisplayAnim()
    {
        foreach (QuizTopElement qt in _quizTopElements)
        {
            qt.DisplayAnswer(true);
            yield return new WaitForSeconds(.3f);
        }
    }

    private void CorrectAnswer(int index)
    {
        if (_quizTopElements[index].Revealed)
            return;

        _quizTopElements[index].Revealed = true;

        _quizTopPlayers.CorrectAnswer(index);

        _answerFinded++;
        _quizTopPlayers.UpdateLifePointsText(-(_totalAnswers - _answerFinded));
        _headerPlayers.UpdateProgression(_answerFinded - 1, _totalAnswers);

        if (_answerFinded == _totalAnswers)
        {
            _bottomError.SetActive(false);
            _bottomEndQuiz.SetActive(true);
        }
    }

    public void WrongAnswer()
    {
        _remainingError--;
        UpdateErrorText();

        if (_remainingError == 0)
        {
            _bottomError.SetActive(false);
            _bottomEndQuiz.SetActive(true);
        }
    }

    private void UpdateErrorText()
    {
        _errorText.text = $"{_remainingError} erreur(s) restante(s)";
        _quizTopPlayers.UpdateErrorText(_errorText.text);
    }

    public void RevealAll()
    {
        _quizTopPlayers.RevealAll();

        foreach (QuizTopElement qt in _quizTopElements)
        {
            if (qt.Revealed)
                continue;

            qt.RevealWrog();
        }
    }

    public void EndQuiz()
    {
        _quizRoomController.UpdateScore(-(_totalAnswers - _answerFinded));
        _quizTopPlayers.Clear();
        StartCoroutine(EndQuizAnim());
    }

    IEnumerator EndQuizAnim()
    {
        foreach (QuizTopElement qt in _quizTopElements)
        {
            qt.HideAnswer();
        }

        _headerPlayers.DisplayView(false);
        _quizTopPlayers.DisplayView(false);

        yield return new WaitForSeconds(1f);

        _viewQuizTop.SetActive(false);
        _quizRoomController.SetUpQuizSelection();
    }
}
