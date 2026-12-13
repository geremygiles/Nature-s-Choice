using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FoxDecisionTree : MonoBehaviour
{
    [SerializeField] float tickTime = 3f;
    float ticker = 0f;

    [SerializeField] int hungryTime = 10;
    [SerializeField] int currentHungry = 0;
    bool hungry = true;

    [SerializeField] int tiredTime = 30;
    [SerializeField] int currentTired = 0;
    bool tired = false;

    bool chasing = false;

    private SphereCollider sphereTrigger;

    [SerializeField] private LayerMask rabbitMask;

    private List<GameObject> rabbitsInRange = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sphereTrigger = GetComponent<SphereCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        ticker += Time.deltaTime;

        if (ticker >= tickTime)
        {
            UpdateStates();
            MakeDecision();
        }
    }

    private void UpdateStates()
    {
        // Update tired
        currentTired++;
        if (currentTired > tiredTime)
        {
            tired = true;
            currentTired = 0;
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

    }
}
