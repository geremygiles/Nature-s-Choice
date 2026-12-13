using Mono.Cecil.Cil;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RabbitStateMachine : MonoBehaviour
{
    private RabbitMovement rabbitMovement;

    [SerializeField] GameObject rabbitPrefab;

    private TileManager tileManager;
    [SerializeField] Vector3Int myTileLoc;
    [SerializeField] Tile myTile;
    [SerializeField] private RabbitState state;

    [SerializeField] private LayerMask groundMask;
    [SerializeField] private LayerMask rabbitMask;

    private SphereCollider sphereTrigger;

    private int hunger = 10;

    private const float EAT_TIME = 5f;

    private const float REPLICATE_TIME = 10f;

    private const float WAIT_TIME = 2f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rabbitMovement = GetComponent<RabbitMovement>();
        sphereTrigger = GetComponent<SphereCollider>();
        tileManager = FindAnyObjectByType<TileManager>();

        StartCoroutine(ChangeState(RabbitState.Wander));
    }

    // Update is called once per frame
    void Update()
    {
        //switch (state)
        //{
        //    case RabbitState.SeekFood:
        //        SeekFood();
        //        break;
        //    case RabbitState.Eating:
        //        Eating();
        //        break;
        //    case RabbitState.Replicating:
        //        Replicating();
        //        break;
        //    case RabbitState.Wander:
        //        break;
        //}
    }

    private IEnumerator ChangeState(RabbitState newState)
    {
        // Wait a few seconds
        yield return new WaitForSeconds(WAIT_TIME / Time.timeScale);

        hunger++;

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
        List<Collider> colliders = new List<Collider>();

        colliders.AddRange(GetCollidersInsideTrigger(groundMask));

        // Choose a random one and set destination
        GameObject target = null;
        while (target == null && colliders.Count > 0)
        {
            int index = Random.Range(0, colliders.Count);
            target = colliders[index].gameObject;
            if (target.GetComponent<Tile>().Type != TileType.Grass)
            {
                colliders.RemoveAt(index);
                target = null;
            }
        }
        if (target != null)
        {
            rabbitMovement.SetTarget(target);
            rabbitMovement.ArrivedAtDestination.AddListener(EndSeekFood);
        }

        // If none, start wander
        else
        {
            StartCoroutine(ChangeState(RabbitState.Wander));
        }
    }

    private void EndSeekFood()
    {
        rabbitMovement.ArrivedAtDestination.RemoveListener(EndSeekFood);

        // Save current tile
        myTileLoc = tileManager.tilemap.WorldToCell(transform.position);
        tileManager.tileLookup.TryGetValue(myTileLoc, out myTile);

        if (myTile != null)
        {
            // start eating
            StartCoroutine(ChangeState(RabbitState.Eating));
        }
        else Debug.LogError("Failed to get tile");

        
    }

    #endregion

    #region Eating

    private void StartEating()
    {
        // Start eating coroutine
        StartCoroutine(WaitForEat());
    }

    private void Eating()
    {
        // If done eating, start wander
    }

    private IEnumerator WaitForEat()
    {
        yield return new WaitForSeconds(EAT_TIME);

        if (myTile != null && myTile.Type == TileType.Grass)
        {
            myTile.Type = TileType.Ground;

            hunger = 0;
        }
        

        StartCoroutine(ChangeState(RabbitState.Wander));
    }

    #endregion

    #region Replicating

    private void StartReplicating()
    {
        // Find all partner in radius
        List<Collider> colliders = new List<Collider>();

        colliders.AddRange(GetCollidersInsideTrigger(rabbitMask));

        // Choose a random one and set destination
        GameObject target = null;
        while (target == null && colliders.Count > 0)
        {
            int index = Random.Range(0, colliders.Count);
            target = colliders[index].gameObject;
            if (!target.gameObject.CompareTag("rabbit") || target.gameObject == gameObject)
            {
                colliders.RemoveAt(index);
                target = null;
            }
        }
        if (target != null)
        {
            rabbitMovement.SetTarget(target);
            rabbitMovement.ArrivedAtDestination.AddListener(EndReplicating);
        }

        // If none, start wander
        else
        {
            StartCoroutine(ChangeState(RabbitState.Wander));
        }
    }

    private void EndReplicating()
    {
        rabbitMovement.ArrivedAtDestination.RemoveListener(EndReplicating);

        // When arrive, spawn another rabbit
        Instantiate(rabbitPrefab, transform.position, Quaternion.identity);

        hunger = 5;

        StartCoroutine(ChangeState(RabbitState.Wander));
    }

    #endregion

    #region Wander

    private void StartWander()
    {
        // Choose a random destination
        float x = Random.Range(-TileManager.TILE_MAP_WIDTH, TileManager.TILE_MAP_WIDTH);
        float z = Random.Range(-TileManager.TILE_MAP_HEIGHT, 0);

        rabbitMovement.SetDestination(new Vector3(x, 0, z));

        rabbitMovement.ArrivedAtDestination.AddListener(EndWander);
    }

    private void EndWander()
    {
        // Unsubscribe from event
        rabbitMovement.ArrivedAtDestination.RemoveListener(EndWander);

        // Either try to eat, replicate, or wander
        if (hunger >= 7) StartCoroutine(ChangeState(RabbitState.SeekFood));
        else if (hunger <= 3) StartCoroutine(ChangeState(RabbitState.Replicating));
        else StartCoroutine(ChangeState(RabbitState.Wander));
    }

    #endregion

    private void OnDrawGizmosSelected()
    {
        if (sphereTrigger == null) return;

        Gizmos.color = Color.yellow;
        Vector3 worldCenter = sphereTrigger.transform.TransformPoint(sphereTrigger.center);
        float maxScale = Mathf.Max(
            sphereTrigger.transform.lossyScale.x,
            sphereTrigger.transform.lossyScale.y,
            sphereTrigger.transform.lossyScale.z
        );
        Gizmos.DrawWireSphere(worldCenter, sphereTrigger.radius * maxScale);
    }

    public Collider[] GetCollidersInsideTrigger(LayerMask targetLayers)
    {
        // Convert local center to world space and apply object scale
        Vector3 worldCenter = sphereTrigger.transform.TransformPoint(sphereTrigger.center);
        float maxScale = Mathf.Max(
        sphereTrigger.transform.lossyScale.x,
        sphereTrigger.transform.lossyScale.y,
        sphereTrigger.transform.lossyScale.z
        );

        float worldRadius = sphereTrigger.radius * maxScale;

        // QueryTriggerInteraction.Collide includes other triggers; use Ignore to skip them
        return Physics.OverlapSphere(worldCenter, worldRadius, targetLayers, QueryTriggerInteraction.Ignore);
    }

}

public enum RabbitState
{
    SeekFood,
    Eating,
    Replicating,
    Wander,
}
