using UnityEngine;

public abstract class QuizBase : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private bool _shuffleList = true;

    public string Name { get { return _name; } }
    public bool ShuffleList { get { return _shuffleList; } }
}
