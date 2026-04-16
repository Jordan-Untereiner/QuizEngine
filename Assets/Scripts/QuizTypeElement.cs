using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizTypeElement : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _text;


    public void Bind(QuizBase quizBase, QuizRoomController quizzRoomController)
    {
        _text.text = quizBase.Name;
        _button.onClick.AddListener(() => quizzRoomController.SelectQuizType(quizBase));
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveAllListeners();
    }
}
