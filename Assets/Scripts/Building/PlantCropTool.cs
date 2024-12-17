using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class PlantCropTool : Placeable
    {
        protected override void WorkDone()
        {
            base.WorkDone();
            var crop = GameData.Instance.SpawnCrop(CellHold.LastCropIndex);
            CellHold.SetPlaceable(crop);
        }
    }
}