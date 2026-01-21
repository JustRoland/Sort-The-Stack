using UnityEngine;

public class MiddleStackStart : MiddleStackBase
{
    private void Start()
    {
        TileReference = PrepareTile(true);
    }

    protected override void OnTileAccepted(Tile tile, FloatingTile floatingTile)
    {
        if (GameManager.Instance.GameMode != GameMode.None) return;
        
        print($"<color=green>{tile.name} is accepted</color>");

        StoreFloatingTile(floatingTile);

        TileReference = PrepareTile(true);
    }

    protected override void OnTileRejected(Tile tile, FloatingTile floatingTile)
    {
        if (GameManager.Instance.GameMode != GameMode.None) return;
        
        print($"<color=red>{tile.name} is rejected</color>");

        StoreFloatingTile(floatingTile);

        TileReference = PrepareTile(true);
        
    }

    protected override void OnTileLifted(Tile tile, FloatingTile floatingTile)
    {
        
    }

    protected override void OnTileReleased(Tile tile, FloatingTile floatingTile)
    {
        
    }

    public override void ResetFloatingTile(FloatingTile floatingTile)
    {
        floatingTile.ResetFloatingTile(transform.position, FloatingTileState.Waiting, $"{floatingTile.name} was reset.");
    }


    protected override Tile PrepareTile(bool interactable)
    {
        print($"{name} is preparing a tile");
        var floatingTile = GetFloatingTile(transform.position, interactable);
        var tile = Instantiate(tilePrefab, floatingTile.transform.position, Quaternion.Euler(0, 0, 0), floatingTile.transform);
        tile.Carrier = floatingTile;
        return tile;
    }
    
}
