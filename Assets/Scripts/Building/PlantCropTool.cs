using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class PlantCropTool : Placeable
    {
        protected override void WorkDone()
        {
            base.WorkDone();
            var price = GameData.Instance.ItemDataManager.GetItemPrice(CellHold.LastCropIndex);
            if (GameData.Instance.TryCostCoins(price))
            {
                var crop = GameData.Instance.SpawnCrop(CellHold.LastCropIndex);
                CellHold.SetPlaceable(crop);
            }
            else
            {
                KillSelf();
            }
        }
    }
}