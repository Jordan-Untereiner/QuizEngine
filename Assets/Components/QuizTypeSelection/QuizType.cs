using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuizText", menuName = "Quiz/Type/QuizText")]
public class QuizText : QuizBase
{
    [Serializable]
    public struct Quiz_Text_Question
    {
        [TextArea(3, 5)] public string Question;
        public string Answer;
        public string Explanation;
    }

    public List<Quiz_Text_Question> Questions = new List<Quiz_Text_Question>();
}

[CreateAssetMenu(fileName = "QuizImage", menuName = "Quiz/Type/QuizImage")]
public class QuizImage : QuizBase
{
    [Serializable]
    public struct Quiz_Image_Question
    {
        public Sprite SpriteQuestion;
        [TextArea(3, 5)] public string Question;
        public string Answer;
        public string Explanation;
    }

    public List<Quiz_Image_Question> Questions = new List<Quiz_Image_Question>();
}