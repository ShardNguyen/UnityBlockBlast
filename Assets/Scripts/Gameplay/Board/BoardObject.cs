using System.Collections.Generic;
using Gameplay.Controllers;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Board
{
    public class BoardObject : MonoBehaviour
    {
        [SerializeField] private Transform _gridContainer;
        [SerializeField] private GridObject _gridPrefab;
        [SerializeField] public BoardSO boardSO;
        public GridObject[,] GridObjects { get; private set; } // Store all grid objects' info

        public int Width => GridObjects?.GetLength(0) ?? 0;
        public int Height => GridObjects?.GetLength(1) ?? 0;

        private void OnEnable()
        {
            GameplayEvents.OnCheckBoard += CheckBoardClear;

        }

        private void OnDisable()
        {
            GameplayEvents.OnCheckBoard -= CheckBoardClear;
        }

        public void Setup(BoardSO boardSO)
        {
            if (boardSO == null) return;

            this.boardSO = boardSO;
            InitiateUI();
        }

        private void InitiateUI()
        {
            if (!boardSO) return;

            // Clear grid container before making a new one
            if (_gridContainer)
            {
                while (_gridContainer.childCount > 0)
                {
                    Destroy(_gridContainer.GetChild(0).gameObject);
                }

                GridObjects = new GridObject[boardSO.width, boardSO.height];

                // Assign each grid object's info the board's array
                for (int i = 0; i < boardSO.height; i++)
                {
                    for (int j = 0; j < boardSO.width; j++)
                    {
                        GridObject newGrid = Instantiate(_gridPrefab, _gridContainer);
                        newGrid.SetPosition(j, i);
                        GridObjects[j, i] = newGrid;
                    }
                }
            }

            GridLayoutGroup gridLayoutGroup = _gridContainer.GetComponent<GridLayoutGroup>();
            if (!gridLayoutGroup) return;

            gridLayoutGroup.constraintCount = Width;
        }

        public GridObject GetGridObject(Vector2Int pos)
        {
            if (pos.x < 0 || pos.y < 0 || pos.x >= GridObjects.GetLength(1) || pos.y >= GridObjects.GetLength(0)) return null;
            return GridObjects[pos.x, pos.y];
        }

        public void CheckBoardClear()
        {
            List<int> rowCleared = GetClearRows();
            List<int> colCleared = GetClearCols();

            for (int i = 0; i < rowCleared.Count; i++)
            {
                EraseRow(rowCleared[i]);
            }

            for (int i = 0; i < colCleared.Count; i++)
            {
                EraseCol(colCleared[i]);
            }
        }

        private List<int> GetClearRows()
        {
            List<int> rowCleared = new List<int>();

            for (int row = 0; row < Height; row++)
            {
                if (IsRowFull(row)) rowCleared.Add(row);
            }

            return rowCleared;
        }

        private List<int> GetClearCols()
        {
            List<int> colCleared = new List<int>();

            for (int col = 0; col < Width; col++)
            {
                if (IsColFull(col)) colCleared.Add(col);
            }

            return colCleared;
        }

        private bool IsRowFull(int row)
        {
            for (int x = 0; x < Width; x++)
            {
                if (!GridObjects[x, row].hasTile)
                {
                    return false;
                }
            }
            return true;
        }

        private bool IsColFull(int col)
        {
            for (int y = 0; y < Height; y++)
            {
                if (!GridObjects[col, y].hasTile)
                {
                    return false;
                }
            }
            return true;
        }

        public void EraseTile(TileObject tile)
        {
            tile.SetGrid(null);
        }

        private void EraseRow(int row)
        {
            for (int x = 0; x < Width; x++)
            {
                EraseTile(GridObjects[x, row].CurrentTile);
            }
        }

        private void EraseCol(int col)
        {
            for (int y = 0; y < Height; y++)
            {
                EraseTile(GridObjects[col, y].CurrentTile);
            }
        }

        private void Start()
        {
            Setup(boardSO);
        }
    }
}

