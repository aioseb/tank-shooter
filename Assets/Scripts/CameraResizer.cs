using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraResizer : MonoBehaviour
{
    public float targetAspect = 16f / 9f;
    public float verticalSize = 5f; // Original camera size for 16:9

    void Start()
    {
        float windowAspect = (float)Screen.width / Screen.height;
        float scale = targetAspect / windowAspect;

        Camera.main.orthographicSize = verticalSize * Mathf.Max(1, scale);
    }
}
