using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizTypeSelectionPlayer : MonoBehaviour
{
    [Header("Quiz Type Selection Player")]
    [SerializeField] private GameObject _view;
    [SerializeField] private Animator _animator;

    [Header("Header")]
    [SerializeField] private TMP_Text _quizPartyName;
    [SerializeField] private TMP_Text _quizProgression;
    [SerializeField] private TMP_Text _quizScoreText;

    [Header("Content")]
    [SerializeField] private Transform _quizTypeContent;
    [SerializeField] private QuizTypeElement _quizTypeElement;
    [SerializeField] private HorizontalLayoutGroup _horizontalLayoutGroup;
    [SerializeField] private string _displayTrigger;
    [SerializeField] private string _hideTrigger;
    [SerializeField] private string _quizTitleTrigger;
    [SerializeField] private TMP_Text _selectedQuizName;
    [SerializeField] private AudioManager _tickSound;

    private List<QuizTypeElement> _quizTypeElementList = new List<QuizTypeElement>();
    public List<QuizTypeElement> QuizTypeElementList
    {
        get { return _quizTypeElementList; }
    }

    private Dictionary<QuizBase, int> _quizTypeQueu = new Dictionary<QuizBase, int>();
    private Coroutine _scoreCoroutine;
    private int _oldestScore = -1;
    private int _newScore;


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
            _animator.SetTrigger(_displayTrigger);
            _horizontalLayoutGroup.enabled = true;
        }
    }

    public void BindName(QuizParty quizParty)
    {
        _quizPartyName.text = quizParty.Name;
    }

    public void SetDefaultScore(int defaultScore)
    {
        _oldestScore = _newScore = defaultScore;
    }

    public void UpdateProgression(int progression, int totalQuiz)
    {
        _quizProgression.text = $"{progression}/{totalQuiz}";
    }

    public void UpdateScore(int score)
    {
        _newScore = score;
    }

    //Appeler dans l'anim d'apparition
    public void UpdateScoreAnim()
    {
        if(_newScore == _oldestScore)
            return;

        if (_scoreCoroutine != null) StopCoroutine(_scoreCoroutine);

        _scoreCoroutine = StartCoroutine(ScoreRollRoutine(_newScore));
    }

    private IEnumerator ScoreRollRoutine(int newScore)
    {
        float duration = 1.8f;
        float elapsed = 0f;
        int oldestScore = _oldestScore;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            _oldestScore = (int)Mathf.Lerp(oldestScore, newScore, t);

            _quizScoreText.text = $"{_oldestScore}<sprite name=heart>";

            _tickSound.PlaySound();

            yield return null;
        }

        // Sécurité : on affiche la valeur exacte à la fin
        _oldestScore = newScore;
        _quizScoreText.text = $"{_oldestScore}<sprite name=heart>";
    }

    public void AddQuizToQueu(QuizBase quizBase, int index)
    {
        _quizTypeQueu.Add(quizBase, index);
    }

    public void BindQuiz()
    {
        foreach (KeyValuePair<QuizBase, int> entry in _quizTypeQueu)
        {
            QuizTypeElement newQuizTypeElement = Instantiate(_quizTypeElement, _quizTypeContent);
            newQuizTypeElement.BindPlayer(entry.Key, entry.Value);

            _quizTypeElementList.Add(newQuizTypeElement);
        }

        _quizTypeQueu.Clear();
    }

    public void SelectQuizAnim(int selectedIndex, string quizName)
    {
        _horizontalLayoutGroup.enabled = false;

        _selectedQuizName.text = quizName;

        foreach (QuizTypeElement quiz in _quizTypeElementList)
        {
            if (quiz.QuizIndex != selectedIndex)
            {
                quiz.HideQuizAnim();
            }
            else
            {
                quiz.StartQuizAnim();
            }
        }

        _animator.SetTrigger(_hideTrigger);
    }

    public void DisplaySelectedQuizName()
    {
        _animator.SetTrigger(_quizTitleTrigger);
    }
}
