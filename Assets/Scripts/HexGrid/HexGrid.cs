using System;
using Lean.Pool;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace Raccoon.Grid
{
    public class HexGrid : MonoBehaviour
    {
        public Color DefaultColor = Color.white;
        public Color TouchedColor = Color.magenta;
        private LayerMask _backLayerMask;
        private HexMesh _hexMesh;
        public TextMeshProUGUI CellLabelPrefab;
        private int Width { get; set; }
        private int Height { get; set; }
        public HexCell CellPrefab;
        public HexCell[] Cells;
        private Canvas _gridCanvas;

        private void Awake()
        {
            _hexMesh = GetComponentInChildren<HexMesh>();
            _gridCanvas = GetComponentInChildren<Canvas>();
        }

        void Start()
        {
            Width = GameConfig.Instance.CoordW;
            Height = GameConfig.Instance.CoordH;
            Cells = new HexCell[4 * Height * Width];
            for (int y = -Height, i = 0; y < Height; y++)
            {
                for (int x = -Width; x < Width; x++)
                {
                    CreateCell(x, y, i++);
                }
            }

            _hexMesh.Triangulate(Cells);
            _backLayerMask = 2 << (_hexMesh.gameObject.layer - 1);
            GameData.Instance.SetGameGrid(this);
        }

        private void InitCells()
        {
            Cells = new HexCell[4 * Height * Width];
            for (int y = -Height, i = 0; y < Height; y++)
            {
                for (int x = -Width; x < Width; x++)
                {
                    CreateCell(x, y, i++);
                }
            }

            _hexMesh.Triangulate(Cells);
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                HandleInput();
            }
        }

        private void HandleInput()
        {
            Ray inputRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(inputRay, out var hit, 100, _backLayerMask.value))
            {
                TouchCell(hit.point);
            }
        }

        private void TouchCell(Vector3 position)
        {
            // debug touch function
            position = transform.InverseTransformPoint(position);
            HexCoordinates coordinates = HexCoordinates.FromPosition(position);

            foreach (var cell in Cells)
            {
                cell.Color = DefaultColor;
            }

            int index = GetIndex(coordinates);
            Cells[index].Color = TouchedColor;
            _hexMesh.Triangulate(Cells);

            Debug.Log("touched at " + coordinates.ToString());
        }

        private int GetIndex(HexCoordinates coordinates)
        {
            return Width + coordinates.X + 2 * (coordinates.Y + Height) * Width + coordinates.Y / 2;
        }

        private void CreateCell(int x, int y, int i)
        {
            var cell = LeanPool.Spawn(CellPrefab);
            cell.transform.SetParent(transform, false);
            cell.Coordinates = HexCoordinates.FromOffsetCoordinates(x, y);
            cell.transform.localPosition = cell.Coordinates.Position;
            cell.Color = DefaultColor;
            Cells[i] = cell;
            // show cell label
            var label = LeanPool.Spawn(CellLabelPrefab, _gridCanvas.transform, false);
            label.rectTransform.anchoredPosition =
                new Vector2(cell.Coordinates.Position.x, cell.Coordinates.Position.y);
            label.text = cell.Coordinates.ToStringOnSeparateLines();
        }

        public HexCell GetCell(HexCoordinates coordinates)
        {
            int index = GetIndex(coordinates);
            return Cells[index];
        }
    }
}