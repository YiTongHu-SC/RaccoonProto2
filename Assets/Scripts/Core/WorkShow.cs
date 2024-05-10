using Lean.Pool;
using MatrixTools;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class WorkShow : MonoBehaviour, IPoolable
    {
        public void SetCell(Int2Cell cell)
        {
            transform.position = cell.Center;
        }

        public void OnSpawn()
        {
        }

        public void OnDespawn()
        {
        }

        private void Update()
        {
            var pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var coord = Int2Coordinate.Vector2ToCoord(pos);
            var cell = GameData.Instance.GameCoord.GetCell(coord);
            SetCell(cell);
            if (Input.GetMouseButtonDown(0))
            {
                if (GameData.Instance.GameCoord.CheckValid(cell))
                {
                    var work = GameData.Instance.SpawnWork();
                    work.SetCurrent(cell);
                    work.SetPos();
                    GameData.Instance.GameCoord.AddWork(work);
                }
            }
        }
    }
}