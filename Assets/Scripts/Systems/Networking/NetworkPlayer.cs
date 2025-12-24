using UnityEngine;

public class NetworkPlayer : MonoBehaviour
{
    [SerializeField] private bool isLocalPlayer = true;

    public bool IsLocal => isLocalPlayer;

    // Future-ready hooks
    public virtual bool HasInputAuthority()
    {
        return IsLocal;
    }

    public virtual bool HasStateAuthority()
    {
        return IsLocal;
    }
}
