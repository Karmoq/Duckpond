using UnityEngine;

public class Wiggle : MonoBehaviour
{
    public Transform TransformToWiggle; // The transform to apply the wiggle effect to
    public Vector3 WiggleStrength = Vector3.one * 0.1f; // Strength of the wiggle effect
    public Vector3 WiggleFrequency = Vector3.one * 1f; // Frequency of the wiggle effect

    [HideInInspector]
    public Vector3 RandomOffset;

    private void Awake()
    {
        RandomOffset = new Vector3(Random.Range(0, WiggleFrequency.x), Random.Range(0, WiggleFrequency.y), Random.Range(0, WiggleFrequency.z));
    }
    
    private void Update()
    {
        var xRotation = Mathf.Sin(Time.time * WiggleFrequency.x + RandomOffset.x) * WiggleStrength.x;
        var yRotation = Mathf.Cos(Time.time * WiggleFrequency.y + RandomOffset.y) * WiggleStrength.y;
        var zRotation = Mathf.Sin(Time.time * WiggleFrequency.z + RandomOffset.z) * WiggleStrength.z;

        TransformToWiggle.transform.localRotation = Quaternion.Euler(xRotation, yRotation, zRotation);
    }
}
