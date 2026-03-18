using UnityEngine;

// f(x) = x^3
public class LinearGraphMovement : MonoBehaviour
{
    [SerializeField] GameObject _obj;
    [SerializeField] GameObject _pointsHolder;
    [SerializeField, Range(2, 25)] int numOfObject = 2;

    [Header("Graph Settings")]
    [SerializeField] float _radius;
    [SerializeField] float _speed;

    GameObject[] points;
    float _pixel;
    Vector3 _scale;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        points = new GameObject[numOfObject];

        _pixel = 0.5f;
        _scale = Vector3.one * _pixel;

        for (int i = 0; i < numOfObject; i++)
        {
            float x = i;
            float y = FunctionHolders.QuadFn(i);

            GameObject point = Instantiate(_obj, new Vector3(x, y, 0), Quaternion.identity);
            point.transform.localScale = _scale;
            points[i] = point;

            point.transform.SetParent(_pointsHolder.transform, false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        foreach (GameObject point in points)
        {
            point.transform.position = new Vector3(point.transform.position.x + Time.deltaTime * _speed, point.transform.position.y + Time.deltaTime * _speed, 0);
        }
    }
}
