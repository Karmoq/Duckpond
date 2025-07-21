using System;
using UnityEngine;

public class Buoyancy : MonoBehaviour
{
    public int WaterLayer;
    public Rigidbody Rigidbody;
    
    public float BuoyancyStrength = 10f; // Adjust this value as needed
    public Transform CenterOfBuoyancy;

    public float DefaultDamping = 0.05f; // Default damping when not submerged
    public float SubmergedDamping = 0.5f; // Damping when submerged
    
    public void OnTriggerStay(Collider other)
    {
        if (other.gameObject.layer != WaterLayer) 
            return;
        
        var waterSurface = other.bounds.max.y;

        var depth = waterSurface - CenterOfBuoyancy.position.y;
        
        Rigidbody.linearDamping = Mathf.Lerp(DefaultDamping, SubmergedDamping, depth * 5f);
        
        // Calculate the buoyancy force
        float buoyancyForce = Mathf.Max(0, depth) * BuoyancyStrength; // Adjust the multiplier as needed
        Vector3 force = new Vector3(0, buoyancyForce * Rigidbody.mass, 0);
            
        // Apply the buoyancy force
        Rigidbody.AddForceAtPosition(force, transform.position + transform.up * 2, ForceMode.Acceleration);
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(CenterOfBuoyancy.transform.position, 0.02f);
    }
}
