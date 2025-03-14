using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Lean.Pool;
using Raccoon.Core;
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
        private int _mapSize;
        public int MapSize => _mapSize;
        public List<Vector2Int> MapCellBound => _mapCellBound;

        private void Awake()
        {
            _hexMesh = GetComponentInChildren<HexMesh>();
            _gridCanvas = GetComponentInChildren<Canvas>();
            _mapCellBound = new List<Vector2Int>();
            Cells = new List<HexCell>();
        }

        void Start()
        {
            _backLayerMask = 2 << (_hexMesh.gameObject.layer - 1);
            GameData.Instance.RegisterGameGrid(this);
        }

        public void Init()
        {
            _mapCellBound.Clear();
            _mapCellBound.Add(GameConfig.Instance.InitBoundMin);
            _mapCellBound.Add(GameConfig.Instance.InitBoundMax);
            _mapSize = GameConfig.Instance.MapSize;
            StartCoroutine(InitCellCoroutine());
        }

        IEnumerator InitCellCoroutine()
        {
            GameData.Instance.IsGridInitComplete = false;
            Cells.Clear();
            var total = 0;
            var count = 0;
            for (int y = _mapCellBound[0].y; y <= _mapCellBound[1].y; y++)
            {
                for (int x = _mapCellBound[0].x; x <= _mapCellBound[1].x; x++)
                {
                    AddCell(x, y);
                    count += 1;
                    total += 1;
                    if (count > 50)
                    {
                        Debug.Log($"Init hex cells: {total}");
                        yield return null;
                        count = 0;
                    }
                }
            }

            yield return null;
            _hexMesh.Triangulate(_mapCellBound);
            GameData.Instance.InitGameGrid();
            Debug.Log($"HexMesh Triangulate");
            yield return null;
            InitHexCellNeighbours();
            Debug.Log($"InitHexCellNeighbours");
            yield return null;
            GameData.Instance.BuildingDataManager.InitRefreshCellState();
            yield return null;
            GameData.Instance.IsGridInitComplete = true;
        }

        private void InitHexCellNeighbours()
        {
            for (int i = 0; i < Cells.Count; i++)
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
            }
        }

        private void Update()
        {
// #if UNITY_EDITOR
//             if (Input.GetMouseButtonDown(0) && ShowDebugColor)
//             {
//                 HandleInput();
//             }
// #endif
        }

        // private void HandleInput()
        // {
        //     Ray inputRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        //     if (Physics.Raycast(inputRay, out var hit, 100, _backLayerMask.value))
        //     {
        //         TouchCell(hit.point);
        //     }
        // }

        private void TouchCell(Vector3 position)
        {
            // debug touch function
            position = transform.InverseTransformPoint(position);
            HexCoordinates coordinates = HexCoordinates.FromPosition(position);
#if UNITY_EDITOR
            Debug.Log("touched at " + coordinates.ToString());
#endif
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

        /// <summary>
        /// 从存档数据加载网格
        /// </summary>
        public void LoadFromSavingData(GameMapData gameMapData)
        {
            _mapCellBound.Clear();
            _mapCellBound.Add(gameMapData.MapCellBound[0]);
            _mapCellBound.Add(gameMapData.MapCellBound[1]);
            _mapSize = gameMapData.MapSize;
            StartCoroutine(InitCellCoroutine());
        }
    }
}