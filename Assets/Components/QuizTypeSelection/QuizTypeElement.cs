using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizTypeElement : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Image _icon;
    [SerializeField] private Image _background;

    private bool _isMaster;

    public void BindMaster(QuizBase quizBase, QuizRoomController quizzRoomController)
    {
        Bind(quizBase);

        _button.onClick.AddListener(() => quizzRoomController.SelectQuizType(quizBase));

        _isMaster = true;
    }

    public void BindPlayer(QuizBase quizBase)
    {
        Bind(quizBase);

        _isMaster = false;
    }

    private void Bind(QuizBase quizBase)
    {
        if (quizBase.Icon == null)
        {
            _text.gameObject.SetActive(true);
            _icon.gameObject.SetActive(false);
            _text.text = quizBase.Name;
        }
        else
        {
            _text.gameObject.SetActive(false);
            _icon.gameObject.SetActive(true);
            _icon.sprite = quizBase.Icon;
        }

        _background.color = quizBase.ThemeColor;
    }

    private void OnDestroy()
    {
        if (_isMaster)
            _button.onClick.RemoveAllListeners();
    }
}
