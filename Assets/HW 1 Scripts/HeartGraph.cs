using UnityEngine;

public class HeartGraph : MonoBehaviour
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
        _spawnedObj.transform.position = new Vector3(HeartMathFormX(_startPos) * _radius, HeartMathFormY(_startPos) * _radius, 0);
    }

    float HeartMathFormX(float input)
    {
        return Mathf.Sqrt(2f) * Mathf.Pow(Mathf.Sin(input), 3f);
    }

    float HeartMathFormY(float input)
    {
        return -Mathf.Pow(Mathf.Cos(input), 3) - Mathf.Pow(Mathf.Cos(input), 2) + (2 * Mathf.Cos(input));
    }
}
