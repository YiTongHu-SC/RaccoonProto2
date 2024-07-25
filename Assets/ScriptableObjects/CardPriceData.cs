using UnityEngine;

namespace Raccoon
{
    [CreateAssetMenu(fileName = "CardPriceData", menuName = "Data/CardPriceData", order = 0)]
    public class CardPriceData : ScriptableObject
    {
        public int ShopRefreshPrice;
        public int BuildingPriceGrowCommon;
        public int BuildingPriceGrowUnCommon;
        public int BuildingPriceGrowRare;
        public float LandPriceGrow;
    }
}