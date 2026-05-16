using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode] // Permet de voir le résultat directement dans l'Editor
[RequireComponent(typeof(GridLayoutGroup))]
public class AutoGridScaler : MonoBehaviour
{
    private GridLayoutGroup _grid;
    private RectTransform _rectTransform;

    [Header("Constraints")]
    [SerializeField] private int _maxColumns = 4;
    [SerializeField] private int _maxRows = 9;

    void Awake()
    {
        _grid = GetComponent<GridLayoutGroup>();
        _rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        UpdateGrid();
    }

    private void UpdateGrid()
    {
        if (_grid == null || _rectTransform == null) return;

        // On récupère le nombre d'enfants actifs
        int childCount = 0;
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf) childCount++;
        }

        if (childCount == 0) return;

        // Calcul dynamique du nombre de colonnes et lignes
        // On remplit d'abord les colonnes jusqu'au max
        int columns = Mathf.Min(childCount, _maxColumns);

        // On calcule le nombre de lignes nécessaires pour tout afficher
        int rows = Mathf.CeilToInt((float)childCount / columns);

        // Si le nombre de lignes dépasse le max, on force à maxRows 
        // (les cellules deviendront plus petites pour compenser)
        if (rows > _maxRows)
        {
            rows = _maxRows;
            // On recalcule les colonnes pour optimiser l'espace si on est au max des lignes
            columns = Mathf.CeilToInt((float)childCount / rows);
            // On s'assure de ne pas dépasser les colonnes max si possible, 
            // mais ici la priorité est de faire rentrer les éléments.
            columns = Mathf.Min(columns, _maxColumns);
        }

        // On récupère la taille utilisable du parent (moins le padding)
        float width = _rectTransform.rect.width - _grid.padding.left - _grid.padding.right;
        float height = _rectTransform.rect.height - _grid.padding.top - _grid.padding.bottom;

        // On calcule la taille de cellule disponible en tenant compte de l'espacement (spacing)
        float cellWidth = (width / columns) - ((columns - 1) * _grid.spacing.x / columns);
        float cellHeight = (height / rows) - ((rows - 1) * _grid.spacing.y / rows);

        // Sécurité pour ne pas avoir de tailles négatives si le spacing est trop grand
        cellWidth = Mathf.Max(cellWidth, 0);
        cellHeight = Mathf.Max(cellHeight, 0);

        // On applique la taille
        _grid.cellSize = new Vector2(cellWidth, cellHeight);
    }
}