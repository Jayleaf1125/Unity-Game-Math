using UnityEngine;

public class Graph : MonoBehaviour
{
    [SerializeField]
    Transform pointObject;

    [SerializeField, Range(10, 100)]
    int resolution = 10;

    Transform[] points;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float px = 2f / resolution;
        points = new Transform[resolution];

        var scale = Vector3.one * px;

        for (int i = 0; i < points.Length; i++)
        {

            //this is all you need to make a simple graph really

            float x = (i + .5f) * px - 1f;
            float y = x * x;
            Transform point = Instantiate(pointObject, new Vector3(x, 0, 0), Quaternion.identity, transform);
            point.localScale = scale;

        }

    }

    void Update()
    {

    }

}
