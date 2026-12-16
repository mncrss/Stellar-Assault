using UnityEngine;

public static class Extensions
{
    public static Vector2 Rotate(this Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
    }

    public static bool IsBelowScreen(this Transform t, float margin = 1f)
    {
        float bottom = Camera.main.ViewportToWorldPoint(new Vector2(0, 0)).y;
        return t.position.y < bottom - margin;
    }

    public static void SetAlpha(this SpriteRenderer sr, float alpha)
    {
        Color c = sr.color;
        c.a = alpha;
        sr.color = c;
    }

    public static string ToPaddedString(this int value, int digits)
    {
        return value.ToString("D" + digits);
    }
}