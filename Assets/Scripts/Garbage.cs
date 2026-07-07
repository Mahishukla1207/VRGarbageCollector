using UnityEngine;

public enum GarbageType
{
    Plastic,
    Paper,
    Metal,
    Organic
}

public class Garbage : MonoBehaviour
{
    public GarbageType type;
}
