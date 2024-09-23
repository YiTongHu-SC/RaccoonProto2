using Steamworks;
using UnityEngine;

namespace SteamWork
{
    public class SteamHelloWorld : MonoBehaviour
    {
        void Start()
        {
            if (SteamManager.Initialized)
            {
                string name = SteamFriends.GetPersonaName();
                Debug.Log(name);
                Debug.Log($"game lang : {SteamApps.GetCurrentGameLanguage()}");
            }
        }
    }
}