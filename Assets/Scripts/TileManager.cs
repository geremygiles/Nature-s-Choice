using UnityEngine;
using UnityEngine.Events;

public class TileManager : MonoBehaviour
{
    Tile[] allTiles;

    [SerializeField] float tickTime = 3f;
    float ticker = 0f;

    public UnityEvent TileUpdate;

    private void OnEnable()
    {
        allTiles = FindObjectsByType<Tile>();

        InitializeAllTiles();
    }

    private void OnDisable()
    {
        TileUpdate.RemoveAllListeners();
    }

    // Update is called once per frame
    void Update()
    {
        ticker += Time.deltaTime;

        if (ticker > tickTime)
        {
            ticker = 0f;

            TileUpdate?.Invoke();
        }
    }

    void InitializeAllTiles()
    {
        foreach (Tile tile in allTiles)
        {
            tile.BindToEvent(TileUpdate);
        }


        //TileUpdate?.Invoke();
    }
}
