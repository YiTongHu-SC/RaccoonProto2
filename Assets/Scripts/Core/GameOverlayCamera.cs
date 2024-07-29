using System;
using Raccoon.Singletons;
using UnityEngine;

namespace Raccoon.Core
{
    public class GameOverlayCamera : MonoBehaviour
    {
        private void Start()
        {
            GameData.Instance.OverlayCamera = this.GetComponent<Camera>();
        }
    }
}