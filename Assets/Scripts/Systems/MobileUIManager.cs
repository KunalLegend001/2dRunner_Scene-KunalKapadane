using UnityEngine;

public class MobileUIManager : MonoBehaviour
{
    private void Awake()
    {
        gameObject.SetActive(PlatformUtils.IsMobile);
    }
}
