using Raccoon.Singletons;
using UnityEngine;

namespace UI
{
    public class Gacha : MonoBehaviour
    {
        
        public void OnPerform()
        {
            GameData.Instance.GetRandomItem();
        }
    }
}