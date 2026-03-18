using UnityEngine;

public class SquareCustomCollisionDetection : MonoBehaviour
{
    [Header("Object Settings")]
    [SerializeField] GameObject _squarePrefab;
    [SerializeField] Color _color;

    [Header("Radius Settings")]
    [SerializeField] float _radius1;
    [SerializeField] float _radius2;

    GameObject _square1;
    GameObject _square2;
    Color _square1Color;
    Color _square2Color;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _square1 = Instantiate(_squarePrefab);
        _square2 = Instantiate(_squarePrefab);

        _square1.gameObject.name = "Square1";
        _square2.gameObject.name = "Square2";

        _color = Color.red;

        _square1Color = _square1.GetComponent<SpriteRenderer>().color;
        _square2Color = _square2.GetComponent<SpriteRenderer>().color;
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
        _square1.transform.position = Camera.main.ScreenToWorldPoint(pos);
    }

    void CheckCollision()
    {
        Vector2 deltaPos = _square1.transform.position - _square2.transform.position;
        float dist = deltaPos.magnitude;
        float rSum = _radius1 * _radius2;

        if (dist < rSum)
        {
            _square1.GetComponent<SpriteRenderer>().color = _color;
            _square2.GetComponent<SpriteRenderer>().color = _color;
        }
        else
        {
            _square1.GetComponent<SpriteRenderer>().color = _square1Color;
            _square2.GetComponent<SpriteRenderer>().color = _square2Color;
        }
    }
}
