using UnityEngine;

public class MobileOnly : MonoBehaviour
{
    public bool showInEditor = false;

    void Awake()
    {
        bool show = Application.isMobilePlatform || (showInEditor && Application.isEditor);
        gameObject.SetActive(show);
    }
}