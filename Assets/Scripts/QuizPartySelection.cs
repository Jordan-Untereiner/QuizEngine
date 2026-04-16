using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuizPartySelection : MonoBehaviour
{
    [SerializeField] private QuizRoomController _quizRoomController;

    [Header("Quiz Party Selection")]
    [SerializeField] private GameObject _view;
    [SerializeField] private Transform _quizPartyContent;
    [SerializeField] private QuizPartyElement _quizPartyElement;
    [SerializeField] private Button _SelectButton;

    public void Init()
    {
        LoadAllQuizParty();
        DisplayView(true);
    }

    public void DisplayView(bool display)
    {
        _view.SetActive(display);
    }

    private void LoadAllQuizParty()
    {
        QuizParty[] AllQuiz = Resources.LoadAll<QuizParty>("QuizParty");

        foreach (QuizParty party in AllQuiz)
        {
            QuizPartyElement newQuizPartElement = Instantiate(_quizPartyElement, _quizPartyContent);
            newQuizPartElement.Bind(party, this);
        }
    }

    //Call by quizPartyElement Button
    public void SelectQuizParty(QuizParty party)
    {
        _quizRoomController.QuizPartySelected = party;

        _SelectButton.interactable = true;
    }
}
