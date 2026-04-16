using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuizParty", menuName = "Quiz/QuizParty")]
public class QuizParty : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private int _startingPoint = 100;
    [SerializeField] private int _pointPerQuestion = 1;
    [SerializeField] private bool _shuffleQuizType = true;
    [SerializeField] private int _nbQuizTypeDraw = 3;
    [SerializeField] private List<QuizBase> _quizBase = new List<QuizBase>();

    public string Name { get { return _name; } }
    public int StartingPoint { get { return _startingPoint; } }
    public int PointPerQuestion { get { return _pointPerQuestion; } }
    public bool ShuffleQuizType { get { return _shuffleQuizType; } }
    public int NbQuizTypeDraw { get {  return _nbQuizTypeDraw;  }   }
    public List<QuizBase> QuizBase { get { return _quizBase; } }
}
