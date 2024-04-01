using System.Collections.Generic;
using Matrix;
using UnityEditor;
using UnityEngine;

namespace Raccoon.Singletons
{
    [CreateAssetMenu(fileName = "GameData", menuName = "Singleton/GameData", order = 0)]
    public class GameData : SingletonScriptableObject<GameData>
    {
        public GameObject ItemGo;
        public List<ItemData> HeroItemData;
        public int Coins { get; private set; }

        public InputManager InputManager { get; set; }

        public override void Init()
        {
            Coins = 0;
            HeroItemData = new List<ItemData>();
        }

        public void RegisterInputManager(InputManager inputManager)
        {
            InputManager = inputManager;
        }

        public void AddCoins(int num)
        {
            Coins += num;
        }

        public void AddHeroItem(ItemData data)
        {
            HeroItemData.Add(data);
        }

        public void RemoveItem(ItemData data)
        {
            HeroItemData.Remove(data);
        }
    }
}