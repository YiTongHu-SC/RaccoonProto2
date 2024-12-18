using UnityEngine;

namespace Raccoon
{
    [CreateAssetMenu(fileName = "CardPriceData", menuName = "Data/CardPriceData", order = 0)]
    public class CardPriceData : ScriptableObject
    {
        public float BuildingPriceGrowCommon = 1.4f;
        public float BuildingPriceGrowUnCommon = 1.4f;
        public float BuildingPriceGrowRare = 1.4f;
        public float LandPriceGrow = 1.5f;
        public int BaseGrowNum = 3;
    }
}