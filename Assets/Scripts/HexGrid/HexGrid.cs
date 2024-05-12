using System;
using Lean.Pool;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace HexGrid
{
    public class HexGrid : MonoBehaviour
    {
        public Color DefaultColor = Color.white;
        public Color TouchedColor = Color.magenta;
        private LayerMask _backLayerMask;
        private HexMesh _hexMesh;
        public TextMeshProUGUI CellLabelPrefab;
        public int Width = 6;
        public int Height = 6;
        public HexCell CellPrefab;
        private HexCell[] _cells;
        private Canvas _gridCanvas;

        private void Awake()
        {
            _hexMesh = GetComponentInChildren<HexMesh>();
            _gridCanvas = GetComponentInChildren<Canvas>();
        }

        void Start()
        {
            _cells = new HexCell[4 * Height * Width];
            for (int y = -Height, i = 0; y < Height; y++)
            {
                for (int x = -Width; x < Width; x++)
                {
                    CreateCell(x, y, i++);
                }
            }

            _hexMesh.Triangulate(_cells);
            _backLayerMask = 2 << (_hexMesh.gameObject.layer - 1);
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

            foreach (var cell in _cells)
            {
                cell.Color = DefaultColor;
            }

            int index = GetIndex(coordinates);
            _cells[index].Color = TouchedColor;
            _hexMesh.Triangulate(_cells);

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
            _cells[i] = cell;
            // show cell label
            var label = LeanPool.Spawn(CellLabelPrefab, _gridCanvas.transform, false);
            label.rectTransform.anchoredPosition =
                new Vector2(cell.Coordinates.Position.x, cell.Coordinates.Position.y);
            label.text = cell.Coordinates.ToStringOnSeparateLines();
        }
    }
}