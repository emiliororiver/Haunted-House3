using UnityEngine;
using UnityEngine.AI;

public class WaypointPatrol : MonoBehaviour
{
    public float moveSpeed = 1.0f;
    public Transform[] waypoints;
    public float waypointReachThreshold = 0.1f;

    [Header("Randomness Settings")]
    public float randomOffsetRange = 0.5f; // max random offset for target
    public float randomSpeedRange = 0.2f; // max variation in speed

    private Rigidbody m_RigidBody;
    private int m_CurrentWaypointIndex;

    // Store the current target with offset
    private Vector3 m_CurrentTarget;
    private float m_CurrentSpeed;

    void Start ()
    {
        m_RigidBody = GetComponent<Rigidbody>();
        SetNextTarget();
    }

    void FixedUpdate ()
    {
        if (waypoints.Length == 0) return;

        Vector3 currentToTarget = m_CurrentTarget - m_RigidBody.position;

        // Check if we've reached the waypoint
        if (currentToTarget.magnitude < waypointReachThreshold)
        {
            m_CurrentWaypointIndex = (m_CurrentWaypointIndex + 1) % waypoints.Length;
            SetNextTarget();
            currentToTarget = m_CurrentTarget - m_RigidBody.position;
        }

        // Rotate and move
        Quaternion forwardRotation = Quaternion.LookRotation(currentToTarget);
        m_RigidBody.MoveRotation(forwardRotation);
        m_RigidBody.MovePosition(m_RigidBody.position + currentToTarget.normalized * m_CurrentSpeed * Time.deltaTime);
    }

    // Set the next waypoint target with a fixed random offset and speed
    void SetNextTarget()
    {
        m_CurrentTarget = waypoints[m_CurrentWaypointIndex].position;
        Vector3 randomOffset = new Vector3(
            Random.Range(-randomOffsetRange, randomOffsetRange),
            0f,
            Random.Range(-randomOffsetRange, randomOffsetRange)
        );
        m_CurrentTarget += randomOffset;

        m_CurrentSpeed = moveSpeed + Random.Range(-randomSpeedRange, randomSpeedRange);
    }
}