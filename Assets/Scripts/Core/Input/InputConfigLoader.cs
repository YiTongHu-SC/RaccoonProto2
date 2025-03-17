using UnityEngine;

namespace Core.Input
{
    public static class InputConfigLoader
    {
        public static IInputHandler LoadPlatformAdapter(RuntimePlatform platform)
        {
            switch (platform)
            {
                case RuntimePlatform.Android:
                    Debug.Log($"Load {platform}");
                    return new MobileInputAdapter();
                case RuntimePlatform.WindowsPlayer:
                    Debug.Log($"Load {platform}");
                    return new DesktopInputAdapter();
                case RuntimePlatform.WindowsEditor:
                    Debug.Log($"Load {platform}");
                    return new DesktopInputAdapter();
                default:
                    Debug.Log($"Load {platform}");
                    return new DesktopInputAdapter();
            }
        }
    }
}