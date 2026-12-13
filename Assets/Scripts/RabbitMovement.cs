using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using static UnityEngine.GraphicsBuffer;

public class RabbitMovement : MonoBehaviour
{
    private TileManager tileManager;

    private NavMeshAgent agent;

    [SerializeField] private GameObject currentTarget;

    private float moveSpeed = 0.25f;

    [SerializeField] private Vector3 currentDestination = Vector3.zero;

    public UnityEvent ArrivedAtDestination;

    private void Start()
    {
        TileManager tileManager = FindAnyObjectByType<TileManager>();
        agent = GetComponent<NavMeshAgent>();

        agent.speed = moveSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        // Has target, go there
        if (currentTarget != null)
        {
            agent.destination = currentTarget.transform.position;
        }

        // Has destination, go there
        else if (currentDestination != Vector3.zero)
        {
            agent.destination = currentDestination;
        }

        // Check arrival
        if (agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending) // arrived
        {
            currentTarget = null;
            currentDestination = Vector3.zero;
            ArrivedAtDestination?.Invoke();
            ArrivedAtDestination?.RemoveAllListeners();
        }

    }

    public void SetDestination(Vector3 destination)
    {
        currentDestination = destination;
        agent.destination = currentDestination;
    }

    public void SetTarget(GameObject target)
    {
        currentTarget = target;
        agent.destination = currentTarget.transform.position;
    }
}
