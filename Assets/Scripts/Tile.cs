using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;
using UnityEngine.WSA;

[RequireComponent(typeof(MeshRenderer))]
public class Tile : MonoBehaviour
{
    [SerializeField]
    Material[] materials;

    MeshRenderer meshRenderer;

    [SerializeField] TileType tileType;

    public TileType Type
    {
        get { return tileType; }
        set { tileType = value; }
    }

    [SerializeField] TileManager tileManager;

    [SerializeField] Tile myTile;
    [SerializeField] Vector3Int myLoc;

    [SerializeField] Tile[] surroundingTiles;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();

        tileManager = FindAnyObjectByType<TileManager>();

        myLoc = tileManager.tilemap.WorldToCell(transform.position);
        tileManager.tileLookup.TryGetValue(myLoc, out myTile);

        GetSurroundingTiles();
    }

    private void GetSurroundingTiles()
    {
        List<Tile> tempTiles = new List<Tile>();
        Tile tempTile = null;

        // loop over the surrounding cells, ignoring (1, 1), (0, 0), and (1, -1) if y is even or ignoring (-1, 1), (0, 0), and (-1, -1) if odd
        int ignoreX;
        if (myLoc.y % 2 == 0) ignoreX = 1;  // even
        else ignoreX = -1;


        for (int x = -1; x <= 1; x++)
        {
            for (int y = 1; y >= -1; y--)
            {
                if ((x == ignoreX && (y == 1 || y == -1)) || x == 0 && y == 0)
                {
                    continue;
                }

                tileManager.tileLookup.TryGetValue(new Vector3Int(myLoc.x + x, myLoc.y + y), out tempTile);
                if (tempTile != null) tempTiles.Add(tempTile);
                tempTile = null;
            }
        }

        surroundingTiles = new Tile[tempTiles.Count];

        for (int i = 0; i < tempTiles.Count; i++)
        {
            surroundingTiles[i] = tempTiles[i];
        }
    }

    public void BindToEvent(UnityEvent tileEvent) 
    {
        tileEvent.AddListener(UpdateTile);
    }


    private void UpdateTile()
    {
        switch (tileType)
        {
            case TileType.Ground:
                // randomly turn to water
                if (Random.Range(0, (int)(1 / (tileManager.waterOdds / 100))) == 0) tileType = TileType.Water;

                break;
            case TileType.Water:

                // if touching ground, turn to water 50% of the time
                foreach (Tile tile in surroundingTiles)
                {
                    if (tile == null) continue;

                    if (tile.tileType == TileType.Ground)
                    {
                        if (Random.Range(0, (int)(1 / tileManager.waterOdds)) == 0) tile.tileType = TileType.Water;
                    }
                }

                // randomly turn to grass
                if (Random.Range(0, (int)(1 / (tileManager.waterOdds / 200))) == 0) tileType = TileType.Grass;


                break;
            case TileType.Grass:

                // if touching water, turn to grass
                foreach (Tile tile in surroundingTiles)
                {
                    if (tile == null) continue;

                    if (tile.tileType == TileType.Water)
                    {
                        tile.tileType = TileType.Grass;
                    }
                }
                break;
        }

        // Update material and other stuff
        meshRenderer.material = materials[(int)tileType];
    }

}

public enum TileType
{
    Ground,
    Water,
    Grass
}