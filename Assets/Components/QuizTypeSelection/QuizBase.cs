using UnityEngine;

public abstract class QuizBase : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private Sprite _icon;
    [SerializeField] private bool _shuffleList = true;
    [SerializeField] private QuizColor _colorPalette;

    public string Name { get { return _name; } }
    public Sprite Icon { get { return _icon; } }
    public bool ShuffleList { get { return _shuffleList; } }

    private Color? _assignedColor;

    public Color ThemeColor
    {
        get
        {
            if (!_assignedColor.HasValue)
            {
                _assignedColor = GetRandomColor();
            }
            return _assignedColor.Value;
        }
    }

    private Color GetRandomColor()
    {
        if (_colorPalette == null || _colorPalette.Color.Count == 0)
        {
            return Color.white;
        }

        int randomIndex = Random.Range(0, _colorPalette.Color.Count);
        return _colorPalette.Color[randomIndex];
    }
}
