using UnityEngine;

public class RabbitStateMachine : MonoBehaviour
{
    private RabbitMovement rabbitMovement;

    private TileManager tileManager;
    [SerializeField] Vector3Int myLoc;

    [SerializeField] Tile[] surroundingTiles;

    private void Start()
    {
        tileManager = FindAnyObjectByType<TileManager>();

        myLoc = tileManager.tilemap.WorldToCell(transform.position);
        tileManager.tileLookup.TryGetValue(myLoc, out myTile);

        GetSurroundingTiles();

    private RabbitState state;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = RabbitState.SeekFood;
    }

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case RabbitState.SeekFood:

                break;
            case RabbitState.Eating:
                break;
            case RabbitState.Replicating:
                break;
        }
    }

    private void SeekFood()
    {

    }

    private void Eating()
    {

    }

    private void Replicating()
    {

    }
}

public enum RabbitState
{
    SeekFood,
    Eating,
    Replicating
}
