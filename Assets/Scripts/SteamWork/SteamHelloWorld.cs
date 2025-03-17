#if UNITY_STANDALONE
using Steamworks;
#endif
using UnityEngine;

namespace SteamWork
{
    public class SteamHelloWorld : MonoBehaviour
    {
        void Start()
        {
#if UNITY_EDITOR && UNITY_STANDALONE
            if (SteamManager.Initialized)
            {
                string name = SteamFriends.GetPersonaName();
                Debug.Log(name);
                Debug.Log($"game lang : {SteamApps.GetCurrentGameLanguage()}");
            }
#endif
        }
    }
}