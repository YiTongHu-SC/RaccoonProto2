using UnityEngine;

namespace GameTest
{
    public class TestFormat : MonoBehaviour
    {
        public float Num;

        [ContextMenu("PerformTest")]
        public void PerformTest()
        {
            Debug.Log("F0: " + Num.ToString("F0"));
            Debug.Log("F1: " + Num.ToString("F1"));
        }
    }
}