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

                _quizTypeSelectionPlayer.BindQuiz(quizBase, index);
            }
        }

        _view.SetActive(true);
    }

    public void SelectQuizType(int index, QuizBase quizBase)
    {
        _quizTypeSelectionPlayer.SelectQuizAnim(index);

        StartCoroutine(WaitAndSelect(10.0f, quizBase)); // Tempo anim selection
    }

    private IEnumerator WaitAndSelect(float seconds, QuizBase quizBase)
    {
        yield return new WaitForSeconds(seconds);

        _quizRoomController.SelectQuizType(quizBase);
    }
}
