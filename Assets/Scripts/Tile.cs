using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(MeshRenderer))]
public class Tile : MonoBehaviour
{
    [SerializeField]
    Material[] materials;

    MeshRenderer meshRenderer;

    [SerializeField] TileType tileType;

    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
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
                // if touching water, turn to water 50% of the time
                break;
            case TileType.Water:
                // if touching grass, turn to grass
                break;
            case TileType.Grass:
                // if eaten, turn to ground
                break;
        }

        // Update material and other stuff
        meshRenderer.material = materials[(int)tileType];
    }

}

enum TileType
{
    Ground,
    Water,
    Grass
}