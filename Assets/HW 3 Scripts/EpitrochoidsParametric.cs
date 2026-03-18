using UnityEngine;

public class EpitrochoidsParametric : MonoBehaviour
{
    [SerializeField] GameObject pointObject;
    [SerializeField] float r0; 
    [SerializeField] float r1; 
    [SerializeField] float distance;

    int resolution = 10;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        var scale = Vector3.one / resolution;
        float t = Time.time;

        // Trochoids Parametric
        float x = (r0 + r1) * Mathf.Cos(t) - distance * Mathf.Cos(((r0+r1) * t)); //write your first function of t here
        float y = (r0 + r1) * Mathf.Sin(t) - distance * Mathf.Sin(((r0 + r1) * t) / r1); //write your second function of t here
        GameObject graph = Instantiate(pointObject, new Vector3(x, y, 0), Quaternion.identity, transform);

        

        //scales your graph points down according to resolution
        graph.transform.localScale = scale;
    }
}
