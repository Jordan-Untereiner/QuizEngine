using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizTopElement : MonoBehaviour
{
    [SerializeField] private TMP_Text _answer;
    [SerializeField] private TMP_Text _index;
    [SerializeField] private Button _button;
    [SerializeField] private Image _background;
    [SerializeField] private Material _backgroundColorCorrect;
    [SerializeField] private Material _backgroundColorWrong;
    [SerializeField] private Animator _animator;
    [SerializeField] private GameObject _masterHide;
    [SerializeField] private AudioManager _moveSound;

    private bool _isRevealed;
    public bool Revealed
    {
        get { return _isRevealed; }
        set { _isRevealed = value; }
    }

    public Button Button => _button;

    public int Index;

    public void SetAnswer(string answerText, int index)
    {
        _answer.text = answerText;
        Index = index;
        _index.text = (index + 1).ToString();
    }

    public void DisplayAnswer(bool isMaster = false)
    {
        _animator.SetTrigger("Display");

        if (isMaster)
        {
            _masterHide.gameObject.SetActive(false);
        }
    }

    public void RevealCorrect()
    {
        _button.interactable = false;
        _background.color = _backgroundColorCorrect.color;
        _animator.SetTrigger("Reveal");
    }

    public void RevealWrog()
    {
        _button.interactable = false;
        _background.color = _backgroundColorWrong.color;
        _animator.SetTrigger("Reveal");
    }

    public void HideAnswer()
    {
        _animator.SetTrigger("Hide");
    }

    public void Movesound()
    {
        _moveSound.PlaySound();
    }
}
