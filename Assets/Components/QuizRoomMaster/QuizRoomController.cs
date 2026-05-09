using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static QuizText;

public class QuizRoomController : MonoBehaviour
{
    [Header("Quiz Party Selection")]
    [SerializeField] private QuizPartySelection _quizPartySelection;
    private QuizParty _quizPartySelected;
    public QuizParty QuizPartySelected
    {
        get { return _quizPartySelected; }
        set { _quizPartySelected = value; }
    }

    [SerializeField] private GameObject _quizEngineText;


    [Header("Info")]
    [SerializeField] private TopInfo _topInfo;


    [Header("Quiz Type Selection")]
    [SerializeField] private QuizTypeSelection _quizTypeSelection;
    private QuizBase _quizBaseSelected;


    [Header("Quiz Rooms")]
    [SerializeField] private RoomQuizText _roomQuizText;
    [SerializeField] private RoomQuizImage _roomQuizImage;
    [SerializeField] private RoomQuizTop _roomQuizTop;


    [HideInInspector] public List<QuizBase> QuizTypeList = new List<QuizBase>();

    private int _quizScore;

    void Awake()
    {
        // On active le deuxième écran (index 1) s'il existe.
        if (Display.displays.Length > 1)
        {
            Display.displays[1].Activate();
        }
    }

    void Start()
    {
        _quizPartySelection.Init();
    }

    #region QuizParty
    //Call by the button selection
    public void SetupQuizParty()
    {
        Debug.Log($"Set up du Quiz Party {_quizPartySelected.Name}");

        _quizEngineText.SetActive(false);

        QuizTypeList = new List<QuizBase>(_quizPartySelected.QuizBase);

        if (_quizPartySelected.ShuffleQuizType)
            ShuffleList(QuizTypeList);

        _topInfo.Init(_quizPartySelected);
        _topInfo.UpdateQuizProgression(_quizPartySelected.QuizBase.Count - QuizTypeList.Count, _quizPartySelected.QuizBase.Count);
        _quizScore = _quizPartySelected.StartingPoint;
        _quizTypeSelection.SetDefaultScore(_quizPartySelected.StartingPoint);
        _topInfo.UpdateScore(_quizScore);

        SetUpQuizSelection();
    }
    #endregion

    #region QuizType
    public void SetUpQuizSelection()
    {
        if (QuizTypeList.Count == 0)
        {
            //FIN DU QUIZZ
            Debug.Log("FIN DU QUIZZ");
            return;
        }

        _quizPartySelection.DisplayView(false);
        _quizTypeSelection.DisplayView(true);

        _topInfo.UpdateQuizProgression(_quizPartySelected.QuizBase.Count - QuizTypeList.Count, _quizPartySelected.QuizBase.Count);
        _quizTypeSelection.UpdateQuizProgression(_quizPartySelected.QuizBase.Count - QuizTypeList.Count, _quizPartySelected.QuizBase.Count);
        _quizTypeSelection.Bind();
    }

    public void SelectQuizType(QuizBase quizBase)
    {
        _quizBaseSelected = quizBase;

        _quizTypeSelection.DisplayView(false);
        SetupQuizType();
    }

    public void SetupQuizType()
    {
        Debug.Log($"Set up du Quiz Type {_quizBaseSelected.Name}");

        QuizTypeList.Remove(_quizBaseSelected);
        _topInfo.UpdateQuizProgression(_quizPartySelected.QuizBase.Count - QuizTypeList.Count, _quizPartySelected.QuizBase.Count);

        switch (_quizBaseSelected)
        {
            case QuizText quizText:
                _roomQuizText.SetUpQuiz(quizText);
                break;
            case QuizImage quizImage:
                _roomQuizImage.SetUpQuiz(quizImage);
                break;
                case QuizTop quizTop:
                _roomQuizTop.SetUpQuiz(quizTop);
                break;
        }
    }

    #endregion

    #region QuizData
    public void UpdateScore(int scorePoint)
    {
        _quizScore += scorePoint;
        _quizTypeSelection.UpdateScore(_quizScore);
        _topInfo.UpdateScore(_quizScore);
    }


    #endregion

    #region Utils
    public void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);

            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
    #endregion
}

//ETAPE
//Intégrer l'UI de selection de quiz (inclure la vie).
//Animation in et out de l'écrand.
//Lorsque je lance l'animation de selection de quizType, lancer le out du screen.
//Puis voir pour ajouter nom du quiz select.