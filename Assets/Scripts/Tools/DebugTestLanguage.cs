using I2.Loc;
using UnityEngine;

namespace Raccoon.Tool
{
    public class DebugTestLanguage : MonoBehaviour
    {
        public void ShowCurrentLanguage()
        {
            Debug.Log($"set language:{LocalizationManager.CurrentLanguage}");
        }
    }
}