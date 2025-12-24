using UnityEngine;

public static class PlatformUtils
{
#if UNITY_ANDROID || UNITY_IOS
    public const bool IsMobile = true;
#else
    public const bool IsMobile = false;
#endif

#if UNITY_STANDALONE || UNITY_EDITOR
    public const bool IsPC = true;
#else
    public const bool IsPC = false;
#endif

#if UNITY_EDITOR
    public const bool IsEditor = true;
#else
    public const bool IsEditor = false;
#endif
}
