using UnityEngine;

public class RandomGraph : MonoBehaviour
{
    [SerializeField] GameObject _obj;
    [SerializeField] float _radius;
    [SerializeField] float _speed;

    GameObject _spawnedObj;
    float _startPos = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _spawnedObj = Instantiate(_obj, new Vector3(0, 0, 0), Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        _startPos += Time.fixedDeltaTime * _speed;
        _spawnedObj.transform.position = new Vector3(MathFormX(_startPos) * _radius, MathFormY(_startPos) * _radius, 0);
    }

    float MathFormX(float x)
    {
        return (Mathf.Pow(4 * Mathf.Cos(x * 2), 3f)) + 1.5f * Mathf.Sin(x*2);
    }

    float MathFormY(float x)
    {
        return -(((4 * Mathf.Cos(x * 2)) + Mathf.Pow(1.5f * Mathf.Sin(x * 2), 2)));
    }
}


