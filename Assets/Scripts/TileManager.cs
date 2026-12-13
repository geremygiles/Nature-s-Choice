using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public class TileManager : MonoBehaviour
{
    Tile[] allTiles;

    [SerializeField] float tickTime = 3f;
    float ticker = 0f;

    public float waterOdds = 0.25f;

    public UnityEvent TileUpdate;

    public Dictionary<Vector3Int, Tile> tileLookup = new();

    public Tilemap tilemap;

    public const float TILE_MAP_WIDTH = 1.75f;

    public const float TILE_MAP_HEIGHT = 2.15f;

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
        ticker += Time.deltaTime * Time.timeScale;

        if (ticker > tickTime)
        {
            ticker = 0f;
            Debug.Log("Invoking");
            TileUpdate?.Invoke();
        }
    }

    void InitializeAllTiles()
    {
        tilemap = FindAnyObjectByType<Tilemap>();
        foreach (Tile tile in allTiles)
        {
            tile.BindToEvent(TileUpdate);

            tileLookup.Add(tilemap.WorldToCell(tile.gameObject.transform.position), tile);
        }


        //TileUpdate?.Invoke();
    }
}
