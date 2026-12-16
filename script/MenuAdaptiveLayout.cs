using System.Collections.Generic;
using UnityEngine;

public class MenuAdaptiveLayout : MonoBehaviour
{
    public RectTransform title;
    public RectTransform[] buttons;
    public RectTransform leaderboardTitle;
    public RectTransform leaderboardText;

    public float titleY = -450f;
    public float topY = 150f;
    public float spacing = 120f;
    public Vector2 portraitSize = new Vector2(600f, 110f);
    public float leaderboardTitleY = 360f;
    public float leaderboardTextY = 190f;

    private struct Saved
    {
        public Vector2 min, max, pos, size, pivot;
    }

    private Dictionary<RectTransform, Saved> saved = new Dictionary<RectTransform, Saved>();
    private bool? wasPortrait;

    void Awake()
    {
        Remember(title);
        foreach (RectTransform b in buttons) Remember(b);
        Remember(leaderboardTitle);
        Remember(leaderboardText);
    }

    void Update()
    {
        bool portrait = Screen.width < Screen.height;
        if (wasPortrait == portrait) return;

        wasPortrait = portrait;
        Apply(portrait);
    }

    void Apply(bool portrait)
    {
        if (!portrait)
        {
            foreach (RectTransform r in new List<RectTransform>(saved.Keys)) Restore(r);
            return;
        }

        Place(title, 1f, new Vector2(0f, titleY));

        int row = 0;
        foreach (RectTransform b in buttons)
        {
            if (b == null || !b.gameObject.activeSelf) continue;

            Place(b, 0.5f, new Vector2(0f, topY - row * spacing));
            b.sizeDelta = portraitSize;
            row++;
        }

        Place(leaderboardTitle, 0f, new Vector2(0f, leaderboardTitleY));
        Place(leaderboardText, 0f, new Vector2(0f, leaderboardTextY));
    }

    void Place(RectTransform r, float anchorY, Vector2 pos)
    {
        if (r == null) return;

        r.anchorMin = new Vector2(0.5f, anchorY);
        r.anchorMax = new Vector2(0.5f, anchorY);
        r.pivot = new Vector2(0.5f, 0.5f);
        r.anchoredPosition = pos;
    }

    void Remember(RectTransform r)
    {
        if (r == null) return;

        Saved s;
        s.min = r.anchorMin;
        s.max = r.anchorMax;
        s.pos = r.anchoredPosition;
        s.size = r.sizeDelta;
        s.pivot = r.pivot;
        saved[r] = s;
    }

    void Restore(RectTransform r)
    {
        Saved s = saved[r];
        r.anchorMin = s.min;
        r.anchorMax = s.max;
        r.pivot = s.pivot;
        r.sizeDelta = s.size;
        r.anchoredPosition = s.pos;
    }
}