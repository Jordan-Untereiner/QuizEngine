using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuizColor", menuName = "Quiz/QuizColor")]
public class QuizColor : ScriptableObject
{
    public List<Color> Color = new List<Color>();
}
