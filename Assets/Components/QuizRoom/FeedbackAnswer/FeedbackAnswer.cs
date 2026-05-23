using UnityEngine;
using UnityEngine.UI;

public class FeedbackAnswer : MonoBehaviour
{
    [SerializeField] private Image _background;
    [SerializeField] private Material _correctColor;
    [SerializeField] private Material _wrongColor;
    [SerializeField] private Animator _animator;

    [Header("Sounds")]
    [SerializeField] private AudioManager _correctSound;
    [SerializeField] private AudioManager _wrongSound;

    public void DisplayCorrectFeedback()
    {
        _background.color = _correctColor.color;
        _animator.SetTrigger("Correct");
        _correctSound.PlaySound();
    }

    public void DisplayWrongFeedback()
    {
        _background.color = _wrongColor.color;
        _animator.SetTrigger("Wrong");
        _wrongSound.PlaySound();
    }

    public void HideAnswerFeedback()
    {
        _animator.SetTrigger("Hide");
    }
}
