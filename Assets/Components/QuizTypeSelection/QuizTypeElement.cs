using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizTypeElement : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Image _icon;
    [SerializeField] private Image _background;

    [Header("Animation")]
    [SerializeField] private Animator _animator;
    private string _appearTrigger = "Appear";
    private string _hideTrigger = "Hide";

    [SerializeField] private AudioManager _moveSound;
    [SerializeField] private AudioManager _whooshSound;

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
        // --- PHASE 1 : Aller au centre ---
        Vector3 startPos = target.localPosition;
        Vector3 centerPos = new Vector3(0, 300, 0);
        Vector3 startScale = target.localScale;
        Vector3 endScale = Vector3.one * 1.5f;

        float elapsed = 0f;
        float duration = 0.5f;

        yield return new WaitForSeconds(0.5f);

        _whooshSound.PlaySound();

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, elapsed / duration);

            target.localPosition = Vector3.Lerp(startPos, centerPos, t);
            target.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }

        // On s'assure d'être pile au centre à la fin de la boucle
        target.localPosition = centerPos;

        // --- PHASE 2 : Attendre 3 secondes au centre ---
        yield return new WaitForSeconds(3.0f);

        // --- PHASE 3 : Sortir vers la gauche ---
        Vector3 exitPos = new Vector3(-1500, 300, 0); // -1500 pour être sûr de sortir de l'écran
        elapsed = 0f;
        float exitDuration = 0.4f; // Sortie un peu plus rapide

        while (elapsed < exitDuration)
        {
            elapsed += Time.deltaTime;
            // On peut utiliser une autre courbe pour la sortie, comme une accélération
            float t = (elapsed / exitDuration) * (elapsed / exitDuration);

            target.localPosition = Vector3.Lerp(centerPos, exitPos, t);
            yield return null;
        }
    }

    public void PlayMoveSound()
    {
        if (!_isMaster)
            _moveSound.PlaySound();
    }

    private void OnDestroy()
    {
        if (_isMaster)
            _button.onClick.RemoveAllListeners();
    }
}
