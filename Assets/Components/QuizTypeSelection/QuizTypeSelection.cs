using System.Collections;
using UnityEngine;

public class QuizTypeSelection : MonoBehaviour
{
    [SerializeField] private QuizRoomController _quizRoomController;
    [SerializeField] private QuizTypeSelectionPlayer _quizTypeSelectionPlayer;

    [Header("Quiz Type Selection")]
    [SerializeField] private GameObject _view;
    [SerializeField] private Transform _quizTypeContent;
    [SerializeField] private QuizTypeElement _quizTypeElement;

    public void DisplayView(bool display = true)
    {
        _view.SetActive(display);
        //_quizTypeSelectionPlayer.NewScore = _quizRoomController.QuizScore;
        _quizTypeSelectionPlayer.DisplayView(display);
    }

    public void Bind()
    {
        foreach (Transform child in _quizTypeContent)
        {
            Destroy(child.gameObject);
        }

        for (int index = 0; index < _quizRoomController.QuizPartySelected.NbQuizTypeDraw; index++)
        {
            if (index < _quizRoomController.QuizTypeList.Count)
            {
                QuizTypeElement newQuizTypeElement = Instantiate(_quizTypeElement, _quizTypeContent);
                QuizBase quizBase = _quizRoomController.QuizTypeList[index];
                newQuizTypeElement.BindMaster(quizBase, index, this);

                _quizTypeSelectionPlayer.AddQuizToQueu(quizBase, index);
            }
        }

        _quizTypeSelectionPlayer.BindName(_quizRoomController.QuizPartySelected);
        _view.SetActive(true);
    }

    //Appelé par les boutons pour choisir qu'elle quiz faire.
    public void SelectQuizType(int index, QuizBase quizBase)
    {
        _quizTypeSelectionPlayer.SelectQuizAnim(index, quizBase.Name);

        StartCoroutine(WaitAndSelect(5.0f, quizBase)); // Tempo anim selection
    }

    public void UpdateQuizProgression(int progression, int totalQuiz)
    {
        _quizTypeSelectionPlayer.UpdateProgression(progression, totalQuiz);
    }

    public void SetDefaultScore(int defaultScore)
    {
        _quizTypeSelectionPlayer.SetDefaultScore(defaultScore);
    }

    public void UpdateScore(int score)
    {
        _quizTypeSelectionPlayer.UpdateScore(score);
    }

    private IEnumerator WaitAndSelect(float seconds, QuizBase quizBase)
    {
        _quizTypeSelectionPlayer.DisplaySelectedQuizName();

        yield return new WaitForSeconds(seconds);

        _quizRoomController.SelectQuizType(quizBase);
    }
}
