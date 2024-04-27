using Raccoon;
using UnityEngine;

namespace Buff
{
    public class BuffObject : MonoBehaviour
    {
        private Hero Owner { get; set; }

        public void Register(Hero owner)
        {
            Owner = owner;
        }

        public void Init()
        {
        }

        public void AddBuff()
        {
        }

        public void RemoveBuff()
        {
        }

        public void TickBuff()
        {
        }
    }
}