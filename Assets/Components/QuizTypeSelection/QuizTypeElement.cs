using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class QuizTypeElement : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Image _icon;
    [SerializeField] private Image _background;

    [Header("Animation")]
    [SerializeField] private Animator _animator;
    [SerializeField] private AnimationClip _appear;
    private string _appearTrigger = "Appear";
    private string _hideTrigger = "Hide";

    private int _quizIndex;
    public int QuizIndex { get { return _quizIndex; } }

    private bool _isMaster;


    public void BindMaster(QuizBase quizBase, int index, QuizTypeSelection quizTypeSelection)
    {
        Bind(quizBase, 1);

        _button.onClick.AddListener(() => quizTypeSelection.SelectQuizType(index, quizBase));

        _isMaster = true;
    }

    public void BindPlayer(QuizBase quizBase, int index)
    {
        Bind(quizBase, index);

        _quizIndex = index;
        _isMaster = false;
    }

    private void Bind(QuizBase quizBase, int index)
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

        StartCoroutine(PlayAnimWithDelay(_appearTrigger, index * .5f));
    }

    public void HideQuizAnim()
    {
        StartCoroutine(PlayAnimWithDelay(_hideTrigger));
    }

    public void StartQuizAnim()
    {
        StartCoroutine(AnimateToCenter(this.transform));
    }

    private IEnumerator PlayAnimWithDelay(string trigger, float delay = 0)
    {
        yield return new WaitForSeconds(delay);

        if (_animator != null)
        {
            _animator.SetTrigger(trigger);
        }
    }

    private IEnumerator AnimateToCenter(Transform target)
    {
        Vector3 startPos = target.localPosition;
        Vector3 endPos = new Vector3(0,300,0);
        Vector3 startScale = target.localScale;
        Vector3 endScale = Vector3.one * 1.5f;

        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // Un petit lissage pour faire plus "pro"
            float curve = Mathf.SmoothStep(0, 1, t);

            target.localPosition = Vector3.Lerp(startPos, endPos, curve);
            target.localScale = Vector3.Lerp(startScale, endScale, curve);

            yield return null;
        }
    }

    private void OnDestroy()
    {
        if (_isMaster)
            _button.onClick.RemoveAllListeners();
    }
}
