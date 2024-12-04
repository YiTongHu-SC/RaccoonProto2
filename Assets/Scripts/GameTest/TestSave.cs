using UnityEngine;

namespace GameTest
{
    public class TestSave : MonoBehaviour
    {
        public string SaveContent;
        public string FilePath;

        public void Save()
        {
            ES3.Save("TestSave", SaveContent, FilePath);
        }
    }
}