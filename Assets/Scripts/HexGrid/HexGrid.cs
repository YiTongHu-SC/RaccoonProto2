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
        private List<Vector2Int> _landCellBound;
        private List<Vector2Int> _mapCellBound;
        private int _lastCellIndex;
        private List<int> _boundCellIndex;

        private void Awake()
        {
            _hexMesh = GetComponentInChildren<HexMesh>();
            _gridCanvas = GetComponentInChildren<Canvas>();
            _landCellBound = new List<Vector2Int>();
            _mapCellBound = new List<Vector2Int>();
            Cells = new List<HexCell>();
            _boundCellIndex = new List<int>();
        }

        void Start()
        {
            _mapCellBound.Add(GameConfig.Instance.InitBoundMin);
            _mapCellBound.Add(GameConfig.Instance.InitBoundMax);
            _landCellBound.Add(new Vector2Int(0, 0));
            _landCellBound.Add(new Vector2Int(0, 0));
            _lastCellIndex = 0;
            InitCells();
            _backLayerMask = 2 << (_hexMesh.gameObject.layer - 1);
            _gridCanvas.gameObject.SetActive(ShowCellLabel);
            GameData.Instance.SetGameGrid(this);
            InitHexCellNeighbours();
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

            _hexMesh.Triangulate(Cells);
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

            foreach (var cell in Cells)
            {
                cell.TestColor = DefaultColor;
            }

            // int index = GameData.Instance.GetCellIndex(coordinates);
            GetCell(coordinates).TestColor = TouchedColor;
            _hexMesh.Triangulate(Cells);

            Debug.Log("touched at " + coordinates.ToString());
        }

        public HexCell GetCell(HexCoordinates coordinates)
        {
            foreach (var cell in Cells)
            {
                if (cell.Coord.Equals(coordinates))
                {
                    return cell;
                }
            }

            return null;
        }

        private void AddCell(int x, int y)
        {
            var cell = LeanPool.Spawn(GameData.Instance.CellPrefab, this.transform, false);
            // cell.Coord = HexCoordinates.FromOffsetCoordinates(x, y);
            cell.Coord = new HexCoordinates(x, y);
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

        public void RefreshMesh()
        {
            // RefreshBound
            var boundMin = Vector2Int.zero;
            var boundMax = Vector2Int.zero;
            foreach (var cell in Cells)
            {
                if (cell.HexCellArea.HexCellState == HexCellState.UnLocked)
                {
                    if (cell.Coord.X > boundMax.x)
                    {
                        boundMax.x = cell.Coord.X;
                    }

                    if (cell.Coord.Y > boundMax.y)
                    {
                        boundMax.y = cell.Coord.Y;
                    }

                    if (cell.Coord.X < boundMin.x)
                    {
                        boundMin.x = cell.Coord.X;
                    }

                    if (cell.Coord.Y < boundMin.y)
                    {
                        boundMin.y = cell.Coord.Y;
                    }
                }
            }

            _landCellBound[0] = boundMin;
            _landCellBound[1] = boundMax;
            var mapBoundMin = boundMin - GameConfig.Instance.BoundOffset * Vector2Int.one;
            var mapBoundMax = boundMax + GameConfig.Instance.BoundOffset * Vector2Int.one;
            mapBoundMin.x = Mathf.Min(mapBoundMin.x, _mapCellBound[0].x);
            mapBoundMin.y = Mathf.Min(mapBoundMin.y, _mapCellBound[0].y);
            mapBoundMax.x = Mathf.Max(mapBoundMax.x, _mapCellBound[1].x);
            mapBoundMax.y = Mathf.Max(mapBoundMax.y, _mapCellBound[1].y);
            // RefreshCells
            var refreshMesh = false;
            for (int y = mapBoundMin.y; y <= mapBoundMax.y; y++)
            {
                for (int x = mapBoundMin.x; x <= mapBoundMax.x; x++)
                {
                    if (x < _mapCellBound[0].x
                        || x > _mapCellBound[1].x
                        || y < _mapCellBound[0].y
                        || y > _mapCellBound[1].y)
                    {
                        AddCell(x, y);
                        refreshMesh = true;
                    }
                }
            }

            if (refreshMesh)
            {
                // TODO: 用平面Mesh代替三角划分
                _hexMesh.Triangulate(Cells);
                InitHexCellNeighbours();
                _mapCellBound[0] = mapBoundMin;
                _mapCellBound[1] = mapBoundMax;
            }
        }
    }
}