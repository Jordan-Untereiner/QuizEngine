using UnityEngine;
using UnityEngine.UI;

public class FeedbackAnswer : MonoBehaviour
{
    [SerializeField] private Image _background;
    [SerializeField] private Material _correctColor;
    [SerializeField] private Material _wrongColor;
    [SerializeField] private Animator _animator;

    public void DisplayCorrectFeedback()
    {
        _background.color = _correctColor.color;
        _animator.SetTrigger("Correct");
    }

    public void DisplayWrongFeedback()
    {
        _background.color = _wrongColor.color;
        _animator.SetTrigger("Wrong");
    }

    public void HideAnswerFeedback()
    {
        _animator.SetTrigger("Hide");
    }
}
