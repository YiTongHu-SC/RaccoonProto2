using Steamworks;
using UnityEngine;

namespace SteamWork
{
    public class SteamHelloWorld : MonoBehaviour
    {
        void Start()
        {
#if UNITY_EDITOR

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