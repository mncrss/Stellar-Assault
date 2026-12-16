/*using UnityEngine;

public class PanelAdaptive : MonoBehaviour
{
    private RectTransform rt;

    void Awake()
    {
        rt = (RectTransform)transform;
    }

    void OnEnable()
    {
        ApplyFullScreen();
    }

    void Update()
    {
        ApplyFullScreen();
    }

    private void ApplyFullScreen()
    {
        if (rt == null) rt = (RectTransform)transform;

        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
    }
}*/
using UnityEngine;

public class PanelAdaptive : MonoBehaviour
{
    public float pcScale = 1.4f;
    public float mobileScale = 1f;

    private RectTransform rt;

    void Awake()
    {
        rt = (RectTransform)transform;
    }

    void Update()
    {
        bool portrait = Screen.width < Screen.height;
        rt.localScale = Vector3.one * (portrait ? mobileScale : pcScale);
    }
}