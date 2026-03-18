using UnityEngine;

public class TrochoidsParametric : MonoBehaviour
{
    [SerializeField] GameObject pointObject;
    [SerializeField] float radius; // a
    [SerializeField] float distance; // b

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

        //
        float x = radius * t - distance * Mathf.Sin(t); //write your first function of t here
        float y = radius - distance * Mathf.Cos(t); //write your second function of t here
        GameObject graph = Instantiate(pointObject, new Vector3(x, y, 0), Quaternion.identity, transform);


        /**
         * 
         * do another parametric curve!!
         *
         **/

        //scales your graph points down according to resolution
        graph.transform.localScale = scale;
    }
}
