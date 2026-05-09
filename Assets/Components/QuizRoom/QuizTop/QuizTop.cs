using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuizTop", menuName = "Quiz/Type/QuizTop")]
public class QuizTop : QuizBase
{
    [SerializeField] private string _question;
    [SerializeField] private int _maxError;
    [SerializeField] private List<string> _choices = new List<string>();

    public string Question => _question;
    public int MaxError => _maxError;
    public List<string> Choices => _choices;
}
