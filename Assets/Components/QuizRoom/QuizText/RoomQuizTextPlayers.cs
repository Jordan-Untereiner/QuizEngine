using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using static QuizText;

public class RoomQuizTextPlayers : MonoBehaviour
{
    [Header("Quiz Text")]
    [SerializeField] private GameObject _view;
    [SerializeField] private TMP_Text _questionQuizText;
    [SerializeField] private TMP_Text _answerQuizText;
    [SerializeField] private GameObject _answerParent;

    [Header("Animation")]
    [SerializeField] private Animator _animator;
    [SerializeField] private AnimationClip _hideQuestion;
    private bool _firstBind;

    public async void DisplayView(bool display = true)
    {
        if (display)
        {
            _firstBind = true;
            //Anim intro
        }
        else
        {
            await PlayAnimation("HideQuestion", _hideQuestion);
        }

        _view.SetActive(display);
    }

    public async void BindQuestion(Quiz_Text_Question question)
    {
        if (!_firstBind)
        {
            await PlayAnimation("HideQuestion", _hideQuestion);
        }
        _firstBind = false;

        _questionQuizText.text = question.Question;
        _answerQuizText.text = question.Answer;

        await PlayAnimation("DisplayQuestion");
    }

    public void DisplayAnswer(bool display = true)
    {
        //anim if true and if false
        _answerParent.SetActive(display);
    }

    //------------------------------------Animation--------------------------------------------

    private async Task PlayAnimation(string triggerName, AnimationClip clip = null)
    {
        _animator.SetTrigger(triggerName);

        if (clip != null)
        {
            // On attend le début effectif de l'animation
            while (_animator.IsInTransition(0))
            {
                await Task.Yield();
            }

            // On attend la durée du clip
            await Task.Delay(System.TimeSpan.FromSeconds(clip.length + 0.05f));
        }
    }
}
