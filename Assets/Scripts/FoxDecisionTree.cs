using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class FoxDecisionTree : MonoBehaviour
{
    [SerializeField] private GameObject foxPrefab;
    [SerializeField] float tickTime = 3f;
    float ticker = 0f;

    [SerializeField] int maxHungryTime = 75;
    [SerializeField] int hungryTime = 45;
    [SerializeField] int currentHungry = 0;
    [SerializeField] bool hungry = false;

    //[SerializeField] int tiredTime = 30;
    //[SerializeField] int currentTired = 0;
    //[SerializeField] bool tired = false;

    [SerializeField] bool chasing = false;
    [SerializeField] bool wandering = false;
    [SerializeField] int replicateTime = 60;
    [SerializeField] int currentReplicate = 0;
    [SerializeField] bool canReplicate = false;
    private GameObject currentTarget;

    [SerializeField] private const float MOVE_SPEED = 1f;

    private SphereCollider sphereTrigger;

    [SerializeField] private LayerMask rabbitMask;

    private GameObject den;

    private NavMeshAgent agent;

    private List<Collider> rabbitsInRange = new();

    private MeshRenderer[] meshRenderers;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        meshRenderers = GetComponentsInChildren<MeshRenderer>();
        sphereTrigger = GetComponent<SphereCollider>();
        sphereTrigger.enabled = false;
        agent = GetComponent<NavMeshAgent>();

        agent.speed = MOVE_SPEED;

        den = GameObject.FindGameObjectWithTag("fox den");

        currentHungry = 0;
        hungry = false;
        currentReplicate = 0;
        canReplicate = false;
    }

    // Update is called once per frame
    void Update()
    {
        ticker += Time.deltaTime * Time.timeScale;

        if (ticker >= tickTime)
        {
            ticker = 0f;
            UpdateStates();
            MakeDecision();

            hungryTime = maxHungryTime - FindObjectsByType<RabbitStateMachine>().Length;
        }

        if (currentTarget != null && !wandering) agent.destination = currentTarget.transform.position;

    }

    private void UpdateStates()
    {
        // Update can replicate
        currentReplicate++;
        if (currentReplicate > replicateTime)
        {
            canReplicate = true;
            currentReplicate = 0;
        }

        // Update hungry
        currentHungry++;
        if (currentHungry > hungryTime)
        {
            hungry = true;
            currentHungry = 0;
        }

        // Update chasing
        rabbitsInRange.Clear();
        rabbitsInRange.AddRange(GetCollidersInsideTrigger(rabbitMask));
        if (rabbitsInRange.Count > 0 && hungry) chasing = true;
        else chasing = false;

        // Update wandering
        if (agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending) // arrived
        {
            currentTarget = null;
            wandering = false;
        }

        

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

    private void MakeDecision()
    {
        if (hungry && chasing)
        {
            // Move towards target
            currentTarget = rabbitsInRange[Random.Range(0, rabbitsInRange.Count)].gameObject;
        }
        else if (hungry)
        {
            // Wander for target
            StartWander();
        }
        else if (canReplicate && !hungry)
        {
            canReplicate = false;
            if (Random.Range(0, 2) == 1) Instantiate(foxPrefab, transform.position, Quaternion.identity);
        }
        else if (!wandering)
        {
            currentTarget = den;
        }
        //else if (tired)
        //{
            // Return to den
        //    currentTarget = den;
        //}
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("rabbit") && hungry)
        {
            Destroy(collision.gameObject);
            currentTarget = null;
            hungry = false;
            wandering = false;
            currentHungry = 0;
            UpdateStates();
            MakeDecision();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("fox den"))
        {
            Hide();
            gameObject.tag = "hidden fox";
            //tired = false;
            //currentTired = 0;
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("fox den"))
        {
            Show();
            gameObject.tag = "fox";
            canReplicate = false;
        }
    }

    private void Hide()
    {
        foreach (MeshRenderer renderer in meshRenderers)
        {
            renderer.enabled = false;
        }
    }

    private void Show()
    {
        foreach (MeshRenderer renderer in meshRenderers)
        {
            renderer.enabled = true;
        }
    }

    private void StartWander()
    {
        Debug.Log("starting wander!");
        // Choose a random destination
        float x = Random.Range(-TileManager.TILE_MAP_WIDTH, TileManager.TILE_MAP_WIDTH);
        float z = Random.Range(-TileManager.TILE_MAP_HEIGHT, 0);

        agent.SetDestination(new Vector3(x, 0, z));
        wandering = true;
    }
}
