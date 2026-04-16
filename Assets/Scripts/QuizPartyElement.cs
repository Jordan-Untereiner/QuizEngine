using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizPartyElement : MonoBehaviour
{
    [SerializeField] private TMP_Text _buttonText;
    [SerializeField] private Button _button;

    public Button Button { get { return _button; } }

    public void Bind(QuizParty quizParty, QuizPartySelection quizPartySelection)
    {
        _buttonText.text = quizParty.Name;

        _button.onClick.AddListener(() => quizPartySelection.SelectQuizParty(quizParty));
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveAllListeners();
    }
}
