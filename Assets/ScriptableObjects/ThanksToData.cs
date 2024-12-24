using System.Collections.Generic;
using UnityEngine;

namespace Raccoon
{
    [CreateAssetMenu(fileName = "ThanksToData", menuName = "Data/ThanksToData", order = 0)]
    public class ThanksToData : ScriptableObject
    {
        public List<string> Contents;
    }
}