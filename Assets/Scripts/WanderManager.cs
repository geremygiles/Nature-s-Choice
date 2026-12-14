using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.EnhancedTouch;

public class WanderManager : MonoBehaviour
{
    NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void Wander()
    {
        // Choose a random destination
        float x = Random.Range(-TileManager.TILE_MAP_WIDTH, TileManager.TILE_MAP_WIDTH);
        float z = Random.Range(-TileManager.TILE_MAP_HEIGHT, 0);

        agent.SetDestination(new Vector3(x, 0, z));
    }
}
