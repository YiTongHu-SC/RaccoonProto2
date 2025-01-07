using System.Collections.Generic;
using Lean.Pool;
using Raccoon.Grid;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class CellHold
    {
        public HexCell Cell;
        public Placeable CurrentPlaceable;
        public bool IsHolding { get; private set; }
        public List<Pawn> Enemies { get; private set; } = new();
        public bool HasEnemy => Enemies.Count != 0;
        public List<Placeable> Placeables { get; private set; } = new();
        public int LastCropIndex { get; set; } = 100000;
        public bool HasPlantTool { get; set; }
        public PlantCropTool PlantTool { get; set; }

        public void SetPlantTool(PlantCropTool plantTool)
        {
            PlantTool = plantTool;
            PlantTool.SetCurrent(this);
            PlantTool.OnPlacePawn();
            HasPlantTool = true;
        }

        public void AddPlaceable(Placeable pawn)
        {
            Placeables.Add(pawn);
        }

        public void RemovePlaceable(Placeable pawn)
        {
            Placeables.Remove(pawn);
        }

        public void AddEnemy(Pawn pawn)
        {
            Enemies.Add(pawn);
        }

        public void RemoveEnemy(Pawn pawn)
        {
            Enemies.Remove(pawn);
        }

        public void SetPlaceable(Placeable placeable)
        {
            // 种植作物时，移除当前存在的种植箱
            if (HasPlantTool)
            {
                PlantTool.KillSelf(); // Despawn时会自动调用DetachBuilding
            }

            // 移除地块上已经存在的Pawn
            if (CurrentPlaceable != null)
            {
                CurrentPlaceable.KillSelf();
            }

            CurrentPlaceable = placeable;
            CurrentPlaceable.SetCurrent(this);
            CurrentPlaceable.OnPlacePawn();
            IsHolding = true;
            if (CurrentPlaceable.ItemType == ItemType.Crop)
            {
                LastCropIndex = CurrentPlaceable.ItemID;
            }
        }

        public void DetachBuilding()
        {
            IsHolding = false;
            CurrentPlaceable = null;
            HasPlantTool = false;
            PlantTool = null;
        }

        public bool TryDeleteCell()
        {
            if (Cell.HexCellArea.HexCellState != HexCellState.UnLocked) return false;
            Cell.HexCellArea.SetHexState(HexCellState.Locked);
            if (!IsHolding || CurrentPlaceable is not Building)
            {
                GameData.Instance.GameCardRecord.RemoveBuilding(GameConfig.Instance.LandID);
            }

            if (IsHolding)
            {
                CurrentPlaceable.KillSelfDelay(0.1f);
            }

            if (HasPlantTool)
            {
                PlantTool.KillSelf();
            }

            GameData.Instance.SpawnFogVfx(Cell.Coord.Position);
            GameEvent.Instance.OnPlayPlaceEvent.RaiseEvent();
            GameData.Instance.BuildingDataManager.RefreshCellState(Cell);
            return true;
        }

        public void HardDeleteCell()
        {
            if (IsHolding)
            {
                CurrentPlaceable.KillSelfDelay(0.1f);
            }

            if (HasPlantTool)
            {
                PlantTool.KillSelf();
            }

            GameData.Instance.SpawnFogVfx(Cell.Coord.Position);
        }
    }
}