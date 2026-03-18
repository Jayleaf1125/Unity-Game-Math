using UnityEngine;

public class SquareAndCircleCustomCollisionDetection : MonoBehaviour
{
    [Header("Object Settings")]
    [SerializeField] GameObject _squarePrefab;
    [SerializeField] GameObject _circlePrefab;
    [SerializeField] Color _color;

    [Header("Radius Settings")]
    [SerializeField] float _radius1;
    [SerializeField] float _radius2;

    GameObject _square;
    GameObject _circle;
    Color _squareColor;
    Color _circleColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _square = Instantiate(_squarePrefab);
        _circle = Instantiate(_circlePrefab);

        _square.gameObject.name = "Square";
        _circle.gameObject.name = "Circle";

        _color = Color.red;

        _squareColor = _square.GetComponent<SpriteRenderer>().color;
        _circleColor = _circle.GetComponent<SpriteRenderer>().color;
    }

    // Update is called once per frame
    void Update()
    {
        MouseInput();
        CheckCollision();
    }

    void MouseInput()
    {
        Vector3 pos = Input.mousePosition;
        pos.z = 4f;
        _square.transform.position = Camera.main.ScreenToWorldPoint(pos);
    }

    void CheckCollision()
    {
        Vector2 deltaPos = _square.transform.position - _circle.transform.position;
        float dist = deltaPos.magnitude;
        float rSum = _radius1 * _radius2;

        if (dist < rSum)
        {
            _square.GetComponent<SpriteRenderer>().color = _color;
            _circle.GetComponent<SpriteRenderer>().color = _color;
        }
        else
        {
            _square.GetComponent<SpriteRenderer>().color = _squareColor;
            _circle.GetComponent<SpriteRenderer>().color = _circleColor;
        }
    }
}
