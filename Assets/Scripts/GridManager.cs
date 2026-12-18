
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GridManager : MonoBehaviour
{
    public GameObject cellPrefab;
    public GameObject victoryPanel;

    public int rows = 4;
    public int columns = 4;

    public float cellSize = 1.5f;
    public float spacing = 0.12f;

    private Dictionary<Transform, List<Vector2Int>> placedPieces =
        new Dictionary<Transform, List<Vector2Int>>();

    private float Pitch
    {
        get { return cellSize + spacing; }
    }

    void Start()
    {
        CreateGrid();

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    void CreateGrid()
    {
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                float totalWidth = columns * Pitch - spacing;
                float totalHeight = rows * Pitch - spacing;

                float startX = -totalWidth / 2f + cellSize / 2f;
                float startY = totalHeight / 2f - cellSize / 2f;

                float x = startX + column * Pitch;
                float y = startY - row * Pitch;

                GameObject cell = Instantiate(cellPrefab, transform);

                cell.transform.localPosition = new Vector3(x, y, 0);
                cell.transform.localScale =
                    new Vector3(cellSize, cellSize, 1);

                cell.name = "Cell_" + row + "_" + column;
            }
        }
    }

    Vector3 GetCellCenter(int row, int column)
    {
        float totalWidth = columns * Pitch - spacing;
        float totalHeight = rows * Pitch - spacing;

        float startX = -totalWidth / 2f + cellSize / 2f;
        float startY = totalHeight / 2f - cellSize / 2f;

        float x = startX + column * Pitch;
        float y = startY - row * Pitch;

        return transform.TransformPoint(new Vector3(x, y, 0));
    }

    public void RemovePiece(Transform piece)
    {
        if (!placedPieces.ContainsKey(piece))
            return;

        foreach (Vector2Int cell in placedPieces[piece])
        {
            owners[cell.x, cell.y] = null;
        }

        placedPieces.Remove(piece);
    }

    private Transform[,] owners
    {
        get
        {
            if (_owners == null)
                _owners = new Transform[rows, columns];

            return _owners;
        }
    }

    private Transform[,] _owners;

    public bool TryPlacePiece(
        Transform piece, out Vector3 newPosition)
    {
        newPosition = piece.position;

        BoxCollider2D[] blocks =
            piece.GetComponentsInChildren<BoxCollider2D>();

        if (blocks.Length == 0)
            return false;

        Vector3 firstPosition = blocks[0].bounds.center;

        float totalWidth = columns * Pitch - spacing;
        float totalHeight = rows * Pitch - spacing;

        float startX = -totalWidth / 2f + cellSize / 2f;
        float startY = totalHeight / 2f - cellSize / 2f;

        Vector3 firstLocal =
            transform.InverseTransformPoint(firstPosition);

        int firstColumn = Mathf.RoundToInt(
            (firstLocal.x - startX) / Pitch);

        int firstRow = Mathf.RoundToInt(
            (startY - firstLocal.y) / Pitch);

        if (firstRow < 0 || firstRow >= rows ||
            firstColumn < 0 || firstColumn >= columns)
            return false;

        Vector3 targetFirst =
            GetCellCenter(firstRow, firstColumn);

        Vector3 moveAmount = targetFirst - firstPosition;
        moveAmount.z = 0;

        List<Vector2Int> newCells = new List<Vector2Int>();

        foreach (BoxCollider2D block in blocks)
        {
            Vector3 futurePosition =
                block.bounds.center + moveAmount;

            Vector3 local =
                transform.InverseTransformPoint(futurePosition);

            int column = Mathf.RoundToInt(
                (local.x - startX) / Pitch);

            int row = Mathf.RoundToInt(
                (startY - local.y) / Pitch);

            if (row < 0 || row >= rows ||
                column < 0 || column >= columns)
                return false;

            Vector3 cellCenter = GetCellCenter(row, column);

            Vector3 difference = cellCenter - futurePosition;
            difference.z = 0;

            if (difference.magnitude > 0.75f)
                return false;

            Transform owner = owners[row, column];

            if (owner != null && owner != piece)
                return false;

            Vector2Int cell = new Vector2Int(row, column);

            if (newCells.Contains(cell))
                return false;

            newCells.Add(cell);
        }

        RemovePiece(piece);

        foreach (Vector2Int cell in newCells)
        {
            owners[cell.x, cell.y] = piece;
        }

        placedPieces[piece] = newCells;

        newPosition = piece.position + moveAmount;

        CheckForVictory();

        return true;
    }

    void CheckForVictory()
    {
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                if (owners[row, column] == null)
                {
                    return;
                }
            }
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        Time.timeScale = 0f;

        Debug.Log("LEVEL COMPLETE!");
    }

    // VICTORY SCREEN BUTTONS

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;

        int nextScene =
            SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Debug.Log("There are no more levels!");
        }
    }

    public void ReplayLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
