using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class QuizTopPlayers : MonoBehaviour
{
    [Header("Quiz Top")]
    [SerializeField] private GameObject _view;
    [SerializeField] private TMP_Text _questionQuizTop;
    [SerializeField] private RectTransform _questionContentTop10;
    [SerializeField] private RectTransform _questionContentTopX;
    [SerializeField] private QuizTopElement _quizTopElement;
    [SerializeField] private TMP_Text _errorText;
    [SerializeField] private TMP_Text _lifePointsText;

    [Header("Animation")]
    [SerializeField] private Animator _animator;
    [SerializeField] private AnimationClip _hide;
    private bool _waitAnim;

    private RectTransform _content;
    private List<QuizTopElement> _quizTopElements = new List<QuizTopElement>();

    public async void DisplayView(bool display = true)
    {
        if (display)
        {
            _animator.SetTrigger("Display");
        }
        else
        {
            foreach (QuizTopElement qt in _quizTopElements)
            {
                qt.HideAnswer();
            }

            await PlayAnimation("Hide", _hide);
        }

        _view.SetActive(display);
    }

    public void SetChoice(QuizTop quizTop)
    {
        _questionQuizTop.text = quizTop.Question;
        _content = quizTop.Choices.Count > 10 ? _questionContentTopX : _questionContentTop10;

        foreach (string answer in quizTop.Choices)
        {
            QuizTopElement newQuizTopElement = Instantiate(_quizTopElement, _content);
            newQuizTopElement.SetAnswer(answer, quizTop.Choices.IndexOf(answer));

            _quizTopElements.Add(newQuizTopElement);
        }

        StartCoroutine(DisplayAnim());
    }

    IEnumerator DisplayAnim()
    {
        foreach (QuizTopElement qt in _quizTopElements)
        {
            qt.DisplayAnswer();
            yield return new WaitForSeconds(.3f);
        }
    }

    public void CorrectAnswer(int index)
    {
        _quizTopElements[index].RevealCorrect();
        _quizTopElements[index].Revealed = true;
    }

    public void UpdateErrorText(string text)
    {
        _errorText.text = text;
    }

    public void UpdateLifePointsText(int lp)
    {
        _lifePointsText.text = $"{lp}<sprite name=heart>";
    }

    public void RevealAll()
    {
        foreach (QuizTopElement qt in _quizTopElements)
        {
            if (qt.Revealed)
                continue;

            qt.RevealWrog();
        }
    }
    public void Clear()
    {
        foreach (QuizTopElement qt in _quizTopElements)
        {
            Destroy(qt.gameObject);
        }
        _quizTopElements.Clear();
    }

    private async Task PlayAnimation(string triggerName, AnimationClip clip)
    {
        _animator.SetTrigger(triggerName);

        if (clip != null)
        {
            _waitAnim = false;

            //float timeOut = clip.length + 0.5f; // Marge de sécurité
            //float timer = 0;

            //while (!_waitAnim && timer < timeOut)
            while (!_waitAnim)
            {
                await Task.Yield();
                //timer += Time.deltaTime;
            }

            _waitAnim = false;
        }
    }

    //Appellé dans l'animation HideQuestion
    public void EndAnimationTrigger()
    {
        _waitAnim = true;
    }
}
