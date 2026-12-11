using UnityEngine;
using UnityEngine.AI;

public class RabbitMovement : MonoBehaviour
{
    private TileManager tileManager;

    private NavMeshAgent agent;

    private float moveSpeed = 1.0f;

    private Vector3 currentDestination = Vector3.zero;

    private void Start()
    {
        TileManager tileManager = FindAnyObjectByType<TileManager>();
        agent.speed = moveSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
