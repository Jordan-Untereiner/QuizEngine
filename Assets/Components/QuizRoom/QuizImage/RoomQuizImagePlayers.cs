using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static QuizImage;

public class RoomQuizImagePlayers : MonoBehaviour
{
    [Header("Quiz Image")]
    [SerializeField] private GameObject _view;
    [SerializeField] private Image _imageQuizImage;
    [SerializeField] private TMP_Text _questionQuizImage;
    [SerializeField] private TMP_Text _answerQuizImage;

    [Header("Animation")]
    [SerializeField] private Animator _animator;
    [SerializeField] private AnimationClip _hideQuestion;
    [SerializeField] private FeedbackAnswer _feedbackAnswer;
    private bool _firstBind;
    private bool _waitAnim;

    public async void DisplayView(bool display = true)
    {
        if (display)
        {
            _firstBind = true;
        }
        else
        {
            DisplayAnswer(false);
            await PlayAnimation("HideQuestion", _hideQuestion);
        }

        _view.SetActive(display);
    }

    public async void BindQuestion(Quiz_Image_Question question)
    {
        if (!_firstBind)
        {
            DisplayAnswer(false);
            await PlayAnimation("HideQuestion", _hideQuestion);
        }
        _firstBind = false;

        _imageQuizImage.sprite = question.SpriteQuestion;
        _questionQuizImage.text = question.Question;
        _answerQuizImage.text = question.Answer;

        PlayAnimation("DisplayQuestion");
    }

    public void DisplayAnswer(bool display = true)
    {
        if (!display)
            _feedbackAnswer.HideAnswerFeedback();

        PlayAnimation(display ? "DisplayAnswer" : "HideAnswer");
    }

    public void AnswerFeedback(bool isCorrect)
    {
        if (isCorrect)
        {
            _feedbackAnswer.DisplayCorrectFeedback();
        }
        else
        {
            _feedbackAnswer.DisplayWrongFeedback();
        }
    }

    //------------------------------------Animation--------------------------------------------

    private void PlayAnimation(string triggerName)
    {
        _animator.SetTrigger(triggerName);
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
