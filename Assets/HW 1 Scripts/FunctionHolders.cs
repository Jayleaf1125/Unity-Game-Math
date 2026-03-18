using UnityEngine;

public class FunctionHolders : MonoBehaviour
{
    public static float QuadFn(float input) => input * input;
    public static float SinFn(float input) => Mathf.Sin(input);
}
