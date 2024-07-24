using UnityEngine;

namespace Raccoon
{
    [CreateAssetMenu(fileName = "CardPoolData", menuName = "Data/CardPoolData", order = 0)]
    public class CardPoolData : ScriptableObject
    {
        public float CValCommon;
        public float CValUnCommon;
        public float CValRare;
        public float CValLand;
    }
}