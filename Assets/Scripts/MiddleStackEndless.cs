using System.Transactions;
using UnityEngine;

public class MiddleStackEndless : MiddleStackBase
{
    private new void OnEnable()
    {
        base.OnEnable();

        TileReference = PrepareTile(true);
    }

    protected override void OnTileAccepted(Tile tile, FloatingTile floatingTile)
    {
        if (GameManager.Instance.GameMode != GameMode.Endless) return;
        
        print($"<color=green>{tile.name} is accepted</color>");
        
        GameManager.Instance.AddPoint();

        StoreFloatingTile(floatingTile);

        TileReference = PrepareTile(true);

    }

    protected override void OnTileRejected(Tile tile, FloatingTile floatingTile)
    {
        if (GameManager.Instance.GameMode != GameMode.Endless) return;
        
        print($"<color=red>{tile.name} is rejected</color>");

        GameManager.Instance.RemovePoint();
        GameManager.Instance.AddStrike();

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
        var floatingTile = GetFloatingTile(transform.position, interactable);
        Tile newTile = Instantiate(tilePrefab, floatingTile.transform.position, Quaternion.Euler(0, 0, 0), floatingTile.transform);
        
        int rand = Random.Range(0, SideStacks.Length);
        SideStack randomSide = SideStacks[rand];
        newTile.Initialize(randomSide.acceptedType, randomSide.color);
        newTile.Carrier = floatingTile;

        return newTile;
    }



}
