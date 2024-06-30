using System.Linq;
using Lean.Pool;
using Raccoon.Singletons;
using TMPro;
using UnityEngine;

namespace Raccoon.Grid
{
    public class HexGrid : MonoBehaviour
    {
        public bool ShowDebugColor;
        public bool ShowCellLabel;
        public Color DefaultColor = Color.white;
        public Color TouchedColor = Color.magenta;
        private LayerMask _backLayerMask;
        private HexMesh _hexMesh;
        public TextMeshProUGUI CellLabelPrefab;
        public int Width { get; set; }
        public int Height { get; set; }
        private Canvas _gridCanvas;
        public HexCell[] Cells { get; set; }

        private void Awake()
        {
            _hexMesh = GetComponentInChildren<HexMesh>();
            _gridCanvas = GetComponentInChildren<Canvas>();
        }

        void Start()
        {
            Width = GameConfig.Instance.CoordW;
            Height = GameConfig.Instance.CoordH;
            InitCells();
            GameData.Instance.SetGameGrid(this);
            _backLayerMask = 2 << (_hexMesh.gameObject.layer - 1);
            _gridCanvas.gameObject.SetActive(ShowCellLabel);
            InitHexCellNeighbours();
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

        private void InitHexCellNeighbours()
        {
            foreach (var current in Cells)
            {
                foreach (var vec in GameData.Instance.NeighbourVec)
                {
                    var neighbour =
                        GameData.Instance.BuildingDataManager.GetNeighbourCell(current, vec);
                    if (neighbour)
                    {
                        current.AddNeighbour(neighbour);
                    }
                }
            }
        }


        private void Update()
        {
            if (Input.GetMouseButtonDown(0) && ShowDebugColor)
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
                cell.TestColor = DefaultColor;
            }

            int index = GameData.Instance.GetCellIndex(coordinates);
            Cells[index].TestColor = TouchedColor;
            _hexMesh.Triangulate(Cells);

            Debug.Log("touched at " + coordinates.ToString());
        }

        private void CreateCell(int x, int y, int i)
        {
            var cell = LeanPool.Spawn(GameData.Instance.CellPrefab, this.transform, false);
            cell.Coord = HexCoordinates.FromOffsetCoordinates(x, y);
            cell.Init();
            Cells[i] = cell;
            if (ShowCellLabel)
            {
                // show cell label
                var label = LeanPool.Spawn(CellLabelPrefab, _gridCanvas.transform, false);
                label.rectTransform.anchoredPosition =
                    new Vector2(cell.Coord.Position.x, cell.Coord.Position.y);
                label.text = cell.Coord.ToStringOnSeparateLines();
            }
        }

        public int GetCellIndex(HexCoordinates coordinates)
        {
            return Width + coordinates.X + 2 * (coordinates.Y + Height) * Width + coordinates.Y / 2;
        }
    }
}