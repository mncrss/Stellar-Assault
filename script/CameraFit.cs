using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    public float portraitWidth = 9f;
    public float landscapeSize = 5f;

    void Update()
    {
        Camera cam = GetComponent<Camera>();
        cam.orthographicSize = (cam.aspect < 1f) ? portraitWidth / (2f * cam.aspect) : landscapeSize;
    }
}