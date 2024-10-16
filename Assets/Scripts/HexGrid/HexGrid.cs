using System.Collections.Generic;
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
        public List<HexCell> Cells;
        private List<Vector2Int> _mapCellBound;
        private int _lastCellIndex;
        private List<int> _boundCellIndex;

        private void Awake()
        {
            _hexMesh = GetComponentInChildren<HexMesh>();
            _gridCanvas = GetComponentInChildren<Canvas>();
            _mapCellBound = new List<Vector2Int>();
            Cells = new List<HexCell>();
            _boundCellIndex = new List<int>();
        }

        void Start()
        {
            _mapCellBound.Add(GameConfig.Instance.InitBoundMin);
            _mapCellBound.Add(GameConfig.Instance.InitBoundMax);
            _lastCellIndex = 0;
            InitCells();
            _backLayerMask = 2 << (_hexMesh.gameObject.layer - 1);
            _gridCanvas.gameObject.SetActive(ShowCellLabel);
            GameData.Instance.SetGameGrid(this);
            InitHexCellNeighbours();

#if UNITY_EDITOR
            Debug.Log("Init hex cells complete.");
#endif
        }

        private void InitCells()
        {
            Cells.Clear();
            for (int y = _mapCellBound[0].y; y <= _mapCellBound[1].y; y++)
            {
                for (int x = _mapCellBound[0].x; x <= _mapCellBound[1].x; x++)
                {
                    AddCell(x, y);
                }
            }

            _hexMesh.Triangulate(_mapCellBound);
        }

        private void InitHexCellNeighbours()
        {
            var bound = new List<int>();
            foreach (var bi in _boundCellIndex)
            {
                var current = Cells[bi];
                current.ClearNeighbour();
                foreach (var vec in GameData.Instance.NeighbourVec)
                {
                    var neighbour = GameData.Instance.BuildingDataManager.GetNeighbourCell(current, vec);
                    if (neighbour)
                    {
                        current.AddNeighbour(neighbour);
                    }
                }

                if (current.Neighbours.Count != 6)
                {
                    bound.Add(bi);
                }
            }

            for (int i = _lastCellIndex; i < Cells.Count; i++)
            {
                var current = Cells[i];
                current.ClearNeighbour();
                foreach (var vec in GameData.Instance.NeighbourVec)
                {
                    var neighbour = GameData.Instance.BuildingDataManager.GetNeighbourCell(current, vec);
                    if (neighbour)
                    {
                        current.AddNeighbour(neighbour);
                    }
                }

                if (current.Neighbours.Count != 6)
                {
                    bound.Add(i);
                }
            }

            _lastCellIndex = Cells.Count;
            _boundCellIndex.Clear();
            _boundCellIndex.AddRange(bound);
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (Input.GetMouseButtonDown(0) && ShowDebugColor)
            {
                HandleInput();
            }
#endif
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
            Debug.Log("touched at " + coordinates.ToString());
        }

        private void AddCell(int x, int y)
        {
            var cell = LeanPool.Spawn(GameData.Instance.CellPrefab, this.transform, false);
            cell.Coord = HexCoordinates.FromOffsetCoordinates(x, y);
            // cell.Coord = new HexCoordinates(x, y);
            cell.Init();
            Cells.Add(cell);
            GameData.Instance.BuildingDataManager.AddCell(cell);
            if (ShowCellLabel)
            {
                // show cell label
                var label = LeanPool.Spawn(CellLabelPrefab, _gridCanvas.transform, false);
                label.rectTransform.anchoredPosition =
                    new Vector2(cell.Coord.Position.x, cell.Coord.Position.y);
                label.text = cell.Coord.ToStringOnSeparateLines();
            }
        }
    }
}