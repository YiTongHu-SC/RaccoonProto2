using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Raccoon.Core
{
    public class RandomLandShow : MonoBehaviour
    {
        public List<GameObject> Pics;
        private int _seed;

        public void InitRandomPic()
        {
            _seed = Random.Range(0, Pics.Count - 1);
            var rotate = Random.Range(0, 5);
            foreach (var pic in Pics)
            {
                pic.SetActive(false);
            }

            Pics[_seed].SetActive(true);
        }

        public void SetShow(bool enable)
        {
            Pics[_seed].SetActive(enable);
        }
    }
}