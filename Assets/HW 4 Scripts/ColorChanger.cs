using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public class ColorChanger : MonoBehaviour
{
    Color color;
    [SerializeField, Range(0f, 1f)] float brightness;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePos = GetMousePos();
        Vector2 polarCoords = RectangularCoordToPolarCoord(mousePos);

        float hue = polarCoords.y;
        float sat = polarCoords.x;

        const float TOTALDEG = 360f;
        const float MAXSCREENWIDTH = 10f;

        color = Color.HSVToRGB(hue / TOTALDEG, sat / MAXSCREENWIDTH, brightness);
        Debug.Log(color);
        Camera.main.backgroundColor = color;
    }

    Vector2 RectangularCoordToPolarCoord(Vector3 mousePos)
    {
        float radius = (mousePos - transform.position).magnitude;
        float angle = Mathf.Atan2(mousePos.y, mousePos.x) * Mathf.Rad2Deg;

        if (angle < 0) angle += 360f;

        return new Vector2(radius, angle);
    }

    Vector3 GetMousePos()
    {
        Vector3 mouse = Input.mousePosition; // raw mouse position on the entire screen
        mouse.z = 10f;
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(mouse);
        return mousePos;
    }
}
