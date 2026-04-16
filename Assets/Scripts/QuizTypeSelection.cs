using UnityEngine;

public class QuizTypeSelection : MonoBehaviour
{
    [SerializeField] private QuizRoomController _quizRoomController;

    [Header("Quiz Type Selection")]
    [SerializeField] private GameObject _view;
    [SerializeField] private Transform _quizTypeContent;
    [SerializeField] private QuizTypeElement _quizTypeElement;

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
                newQuizTypeElement.Bind(_quizRoomController.QuizTypeList[i], _quizRoomController);
            }
        }

        _view.SetActive(true);
    }

    public void CloseView()
    {
        _view.SetActive(false);
    }
}
