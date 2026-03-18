using UnityEngine;

public class SinGraph : MonoBehaviour
{
    [SerializeField] GameObject _obj;
    [SerializeField] float _radius;
    [SerializeField] float _speed;
    [SerializeField] bool _isSin;

    GameObject _spawnedObj;
    float _startPos = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _spawnedObj = Instantiate(_obj, new Vector3(Mathf.Cos(_startPos), Mathf.Sin(_startPos), 0), Quaternion.identity);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        _startPos += Time.fixedDeltaTime * _speed;
        float newVal = _isSin ? Mathf.Sin(_startPos) * _radius : Mathf.Cos(_startPos) * _radius;
        _spawnedObj.transform.position = new Vector3(newVal, newVal, 0);
    }
}
