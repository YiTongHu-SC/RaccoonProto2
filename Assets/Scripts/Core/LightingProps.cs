using System.Collections;
using Lean.Pool;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class LightingProps : MonoBehaviour, IPropController
    {
        private float LightingRate { get; set; }
        private float LightingTimer { get; set; }
        private float LightingDuration { get; set; }

        public void Init()
        {
            LightingTimer = 0;
            LightingRate = GameConfig.Instance.LightingRate;
            LightingDuration = 1 / LightingRate;
        }

        public void Tick(float deltaTime)
        {
            if (GameData.Instance.SaveManager.IsZenMode) return;
            if (!GameData.Instance.IsOnRain) return;
            LightingTimer += deltaTime;
            if (LightingTimer > LightingDuration)
            {
                Lighting();
            }
        }

        private void Lighting()
        {
            LightingTimer = 0;
            var cellNum = GameData.Instance.BuildingDataManager.DynamicCells.Count;
            var cell = GameData.Instance.BuildingDataManager.DynamicCells[Random.Range(0, cellNum - 1)];
            Vector3 pos;
            if (TryGerLightingRod(cell, out var target))
            {
                pos = target.Position;
            }
            else
            {
                pos = cell.Coord.Position;
                StartCoroutine(DeActiveCellDelay(cell, 0.3f));
            }

            LeanPool.Spawn(GameData.Instance.LightingVfxPrefab, pos, Quaternion.identity);
            GameEvent.Instance.ThunderEvent.RaiseEvent();
        }

        private IEnumerator DeActiveCellDelay(HexCell cell, float delay)
        {
            yield return new WaitForSeconds(delay);
            cell.CellHold.HardDeleteCell();
            cell.HexCellArea.SetHexState(HexCellState.DeActive);
        }

        private bool TryGerLightingRod(HexCell cell, out Placeable target)
        {
            target = null;
            foreach (var placeable in cell.CellHold.Placeables)
            {
                if (placeable.ItemID == 200024)
                {
                    target = placeable;
                    return true;
                }
            }

            return false;
        }
    }
}