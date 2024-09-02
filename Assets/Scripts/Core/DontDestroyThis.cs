using UnityEngine;

namespace Raccoon.Core
{
    public class DontDestroyThis : MonoBehaviour
    {
        private void Start()
        {
            DontDestroyOnLoad(this.gameObject);
        }
    }
}