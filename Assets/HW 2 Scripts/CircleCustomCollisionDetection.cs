using UnityEngine;
using UnityEngine.Rendering;

public class CircleCustomCollisionDetection : MonoBehaviour
{
    [Header("Object Settings")]
    [SerializeField] GameObject _circlePrefab;
    [SerializeField] Color _color;

    [Header("Radius Settings")]
    [SerializeField] float _radius1;
    [SerializeField] float _radius2;
    
    GameObject _circle1;
    GameObject _circle2;
    Color _circle1Color;
    Color _circle2Color;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _circle1 = Instantiate(_circlePrefab);
        _circle2 = Instantiate(_circlePrefab);

        _circle1.gameObject.name = "Circle1";
        _circle2.gameObject.name = "Circle2";

        _color = Color.red;
        _circle1Color = _circle1.GetComponent<SpriteRenderer>().color;
        _circle2Color = _circle2.GetComponent<SpriteRenderer>().color;

        //_circle1.transform.localScale = Vector3.one * _radius1 * 2f;
        //_circle2.transform.localScale = Vector3.one * _radius2 * 2f;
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
        _circle1.transform.position = Camera.main.ScreenToWorldPoint(pos);
    }

    void CheckCollision()
    {
        Vector2 deltaPos = _circle2.transform.position - _circle1.transform.position;
        float dist = deltaPos.magnitude;
        float rSum = _radius1 * _radius2;

        if (dist < rSum)
        {
            _circle1.GetComponent<SpriteRenderer>().color = _color;
            _circle2.GetComponent<SpriteRenderer>().color = _color;
        } else
        {
            _circle1.GetComponent<SpriteRenderer>().color = _circle1Color;
            _circle2.GetComponent<SpriteRenderer>().color = _circle2Color;
        }
    }
}
