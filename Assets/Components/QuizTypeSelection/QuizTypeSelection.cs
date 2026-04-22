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
        _quizTypeSelectionPlayer.DisplayView(display);
    }

    public void Bind()
    {
        foreach(Transform child in _quizTypeContent)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < _quizRoomController.QuizPartySelected.NbQuizTypeDraw; i++)
        {
            if (i < _quizRoomController.QuizTypeList.Count)
            {
                QuizTypeElement newQuizTypeElement = Instantiate(_quizTypeElement, _quizTypeContent);
                QuizBase quizBase = _quizRoomController.QuizTypeList[i];
                newQuizTypeElement.BindMaster(quizBase, _quizRoomController);

                _quizTypeSelectionPlayer.BindQuiz(quizBase);
            }
        }

        _view.SetActive(true);
    }
}
