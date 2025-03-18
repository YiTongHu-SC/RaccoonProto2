#if !(UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX || UNITY_STANDALONE_OSX || STEAMWORKS_WIN || STEAMWORKS_LIN_OSX)
#define DISABLESTEAMWORKS
# endif

#if !DISABLESTEAMWORKS

using Steamworks;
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

#endif