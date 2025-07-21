using UnityEngine;
using Random = UnityEngine.Random;

public class Wanderer : MonoBehaviour
{
    public Rigidbody Rigidbody;
    
    public Vector3 CurrentTarget;
    
    public float WanderRadius = 5f; // Radius within which the wanderer will move
    public float TargetThreshold = 0.1f; // Distance to the target position to consider it reached
    
    public float WanderSpeed = .5f; // Speed at which the wanderer moves
    
    public float PauseTime = 2f; // Time to wait at the target position before moving again
    public float WaitTimer = 0f; // Timer to track waiting time

    public float AngleThreshold = 10f; // Angle threshold for turning
    public Transform HookTransform;
    public void Start()
    {
        // Set an initial target position within the wander radius
        SetNewTarget();
    }

    public void Update()
    {
        if (WaitTimer > 0f)
        {
            WaitTimer -= Time.deltaTime;
            return;
        }

        if (Vector3.Distance(HookTransform.position, CurrentTarget) < TargetThreshold)
        {
            WaitTimer = PauseTime;
            SetNewTarget();
            return;
        }
        
        // Move towards the target position
        Vector3 direction = (CurrentTarget - HookTransform.position).normalized;
        
        var currentTarget2D = new Vector2(CurrentTarget.x, CurrentTarget.z);
        var hookPosition2D = new Vector2(HookTransform.position.x, HookTransform.position.z);
        var direction2D = (hookPosition2D - currentTarget2D).normalized;
        var forward2D = new Vector2(HookTransform.forward.x, HookTransform.forward.z).normalized;
        var angle = Vector2.SignedAngle(direction2D, forward2D);

        var torque = Mathf.Clamp(angle * 0.5f, -1f, 1f) * 0.1f;

        Rigidbody.AddTorque(Vector3.up * torque, ForceMode.Force);

        var angularVelocity = Rigidbody.angularVelocity.magnitude;
        Rigidbody.angularDamping = Mathf.Lerp(0, 10, (angularVelocity + 0.5f) * 5f);

        if (angle > AngleThreshold || angle < -AngleThreshold) 
            return;
        
        Rigidbody.AddForceAtPosition(direction * WanderSpeed, HookTransform.position, ForceMode.Acceleration);
    }

    private void SetNewTarget()
    {
        int attempts = 0;
        while (attempts++ < 10)
        {
            var newTarget = GetNewRandomPosition();
            if (GetWaterPosition(newTarget) is not { } waterPosition) 
                continue;
            
            CurrentTarget = waterPosition;
            return;
        }
    }

    private static Vector3? GetWaterPosition(Vector3 position)
    {
        if (!Physics.Raycast(position, Vector3.down, out var raycastHit, 100f, LayerMask.GetMask("Water")))
            return null;
        
        return raycastHit.point;
    }

    private Vector3 GetNewRandomPosition()
    {
        var offset = Random.insideUnitCircle * WanderRadius;
        return transform.position + new Vector3(offset.x, 0, offset.y);
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(CurrentTarget, 0.1f);
        
        Gizmos.DrawLine(transform.position, CurrentTarget);
    }
}
