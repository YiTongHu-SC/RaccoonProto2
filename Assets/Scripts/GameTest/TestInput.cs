using UnityEngine;

namespace GameTest
{
    public class TestInput : MonoBehaviour
    {
        public GameObject TestGameObject;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.U))
            {
                TestGameObject.SetActive(true);
            }

            if (Input.GetKeyDown(KeyCode.I))
            {
                TestGameObject.SetActive(false);
            }
        }
    }
}