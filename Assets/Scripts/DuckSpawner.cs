using System;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

public class DuckSpawner : MonoBehaviour
{
    public GameObject DuckPrefab;

    public Bounds SpawnBounds;
    
    public int InitialDuckCount = 1;

    private void Start()
    {
        for (int i = 0; i < InitialDuckCount; i++)
            SpawnDuck();
    }
    
    [Button]
    public Duck SpawnDuck()
    {
        if (DuckPrefab == null)
        {
            Debug.LogError("DuckPrefab is not assigned.");
            return null;
        }
        
        // Generate a random position within the specified bounds
        Vector3 position = transform.position +
            new Vector3(
                Random.Range(SpawnBounds.min.x, SpawnBounds.max.x),
                Random.Range(SpawnBounds.min.y, SpawnBounds.max.y),
                Random.Range(SpawnBounds.min.z, SpawnBounds.max.z)
            );

        var rotation = Quaternion.Euler(Random.Range(-10, 10), Random.Range(0, 360), Random.Range(-10, 10));
        
        return Instantiate(DuckPrefab, position, rotation).GetComponent<Duck>();
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(transform.position + SpawnBounds.center, SpawnBounds.size);
    }
}
