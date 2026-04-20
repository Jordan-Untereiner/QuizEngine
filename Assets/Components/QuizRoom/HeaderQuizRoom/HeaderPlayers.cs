using TMPro;
using UnityEngine;

public class HeaderPlayers : MonoBehaviour
{
    [Header("Header Player")]
    [SerializeField] private GameObject _view;
    [SerializeField] private Animator _animator;
    [SerializeField] private TMP_Text _quizName;
    [SerializeField] private TMP_Text _quizProgression;

    public void DisplayView(bool display = true)
    {
        _animator.SetTrigger(display ? "Display" : "Hide");
    }

    public void Bind(QuizBase quizBase)
    {
        DisplayView();

        _quizName.text = quizBase.Name;
    }

    public void UpdateProgression(int progression, int total)
    {
        _quizProgression.text = $"{progression + 1}/{total}";
    }
}
