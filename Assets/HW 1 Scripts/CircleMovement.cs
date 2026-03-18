using Unity.Mathematics.Geometry;
using UnityEngine;

// f(x, y, r) = (rcos(x), rsin(x))

public class CircleMovement : MonoBehaviour
{
    [SerializeField] GameObject _obj;
    [SerializeField] float _radius;
    [SerializeField] float _speed;

    GameObject _spawnedObj;
    float _startPos = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _spawnedObj = Instantiate(_obj, new Vector3(Mathf.Cos(_startPos), Mathf.Sin(_startPos), 0), Quaternion.identity);        
    }

    private void FixedUpdate()
    {
        _startPos += Time.fixedDeltaTime * _speed;
        _spawnedObj.transform.position = new Vector3(Mathf.Cos(_startPos) * _radius, Mathf.Sin(_startPos) * _radius, 0);
    }
}
