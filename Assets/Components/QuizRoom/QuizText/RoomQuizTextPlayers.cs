using System.Collections.Generic;
using System.Threading;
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
    private bool _waitAnim;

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
            Debug.Log("FINI");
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

    public void EndAnimationTrigger()
    {
        _waitAnim = true;
    }
}
