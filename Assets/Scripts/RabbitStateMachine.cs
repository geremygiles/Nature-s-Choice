using System.Collections;
using UnityEngine;

public class RabbitStateMachine : MonoBehaviour
{
    private RabbitMovement rabbitMovement;

    private TileManager tileManager;
    [SerializeField] Vector3Int myTile;
    private RabbitState state;

    private const float EAT_TIME = 5f;

    private const float REPLICATE_TIME = 10f;

    private const float WAIT_TIME = 2f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rabbitMovement = GetComponent<RabbitMovement>();
        StartCoroutine(ChangeState(RabbitState.Wander));
    }

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case RabbitState.SeekFood:
                SeekFood();
                break;
            case RabbitState.Eating:
                Eating();
                break;
            case RabbitState.Replicating:
                Replicating();
                break;
            case RabbitState.Wander:
                break;
        }
    }

    private IEnumerator ChangeState(RabbitState newState)
    {
        // Wait a few seconds
        yield return new WaitForSeconds(WAIT_TIME);

        state = newState;

        switch (state)
        {
            case RabbitState.SeekFood:
                StartSeekFood();
                break;
            case RabbitState.Eating:
                StartEating();
                break;
            case RabbitState.Replicating:
                StartReplicating();
                break;
            case RabbitState.Wander:
                StartWander();
                break;
        }
    }

    #region Seek Food

    private void StartSeekFood()
    {
        // Find all grass in radius
        
        // Choose a random one and set destination

        // If none, start wander
    }

    private void SeekFood()
    {
        // Move towards destination

        // If arrive, start eating
    }

    #endregion

    #region Eating

    private void StartEating()
    {
        // Start eating coroutine
    }

    private void Eating()
    {
        // If done eating, start wander
    }

    private IEnumerator WaitForEat()
    {
        yield return new WaitForSeconds(EAT_TIME);

        ChangeState(RabbitState.Wander);
    }

    #endregion

    #region Replicating

    private void StartReplicating()
    {
        // Find all partner in radius

        // Choose a random one and set destination

        // If none, start wander
    }

    private void Replicating()
    {
        // If arrive, start Replicating Coroutine
    }

    #endregion

    #region Wander

    private void StartWander()
    {
        Debug.Log("starting wander!");
        // Choose a random destination
        float x = Random.Range(-TileManager.TILE_MAP_WIDTH, TileManager.TILE_MAP_WIDTH);
        float z = Random.Range(-TileManager.TILE_MAP_HEIGHT, 0);

        rabbitMovement.SetDestination(new Vector3(x, 0, z));

        rabbitMovement.ArrivedAtDestination.AddListener(EndWander);
    }

    private void EndWander()
    {
        Debug.Log("Done wandering!");
        // Unsubscribe from event
        rabbitMovement.ArrivedAtDestination.RemoveListener(EndWander);

        // Either try to eat, replicate, or wander
        int decision = Random.Range(0, 0);

        switch (decision)
        {
            case 0: // Wander
                StartCoroutine(ChangeState(RabbitState.Wander)); 
                break;
            case 1: // Seek food
                StartCoroutine(ChangeState(RabbitState.SeekFood));
                break;
            case 2: // Replicate
                StartCoroutine(ChangeState(RabbitState.Replicating));
                break;
        }
    }

    #endregion

}

public enum RabbitState
{
    SeekFood,
    Eating,
    Replicating,
    Wander,
}
