using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public class MiddleStackLimted : MiddleStackBase
{
    [SerializeField] private int numberOfTiles;

    [Header("Events")]
    [SerializeField] private UnityEvent onTilesEmptyEvent;

    private AudioSource _audioSource;

    private new void OnEnable()
    {
        base.OnEnable();

        _audioSource = GetComponent<AudioSource>();

        //instantiate tiles
        for (int i = 0; i < numberOfTiles; i++)
        {
            Tiles.Add(Instantiate(tilePrefab, transform.position, Quaternion.Euler(0, 0, 0), transform));

            int rand = Random.Range(0, SideStacks.Length);
            SideStack randomSide = SideStacks[rand];
            Tiles[i].Initialize(randomSide.acceptedType, randomSide.color);
            Tiles[i].transform.localPosition += stackedTileOffset * i;
            Tiles[i].GetComponent<SpriteRenderer>().sortingOrder = i + 1;

        }

        TileReference = PrepareTile(true);
    }

    protected override Tile PrepareTile(bool interactable) {
        print($"<color=yellow>{name} is preparing a tile...</color>");
        Debug.Assert(Tiles.Count > 0, "There are no more tiles in the stack.");
        
        if (Tiles.Count == 0) return null;
        
        var tile = Tiles.LastOrDefault(t => t.Carrier == null);
        if (!tile) return null;
        var floatingTile = GetFloatingTile(tile.transform.position, interactable);
        floatingTile.Cargo = tile;
        tile.transform.parent = floatingTile.transform;
        tile.Carrier = floatingTile;

        
        print($"{tile.name} is attached to {floatingTile.name}");
        return tile;
    }

    protected override void OnTileAccepted(Tile tile, FloatingTile floatingTile)
    {
        if (GameManager.Instance.GameMode != GameMode.Limited) return;
        
        print($"<color=green>{tile.name} is accepted</color>");

        Tiles.Remove(tile);
        GameManager.Instance.AddPoint();

        if (Tiles.Count == 0)
        {
            _audioSource.Play();
            onTilesEmptyEvent.Invoke();
            return;
        }

        StoreFloatingTile(floatingTile);

        if (FloatingTiles.Any(t => t.State == FloatingTileState.Waiting)) return;
        TileReference = PrepareTile(true);
    }

    protected override void OnTileRejected(Tile tile, FloatingTile floatingTile)
    {
        if (GameManager.Instance.GameMode != GameMode.Limited) return;

        print($"<color=red>{tile.name} is rejected</color>");
        
        Tiles.Remove(tile);
        GameManager.Instance.AddStrike();

        //add a new tile to the bottom of the stack  ---- FIX RANDOM NEW TILE?
        int rand = Random.Range(0, SideStacks.Length);
        SideStack randomSide = SideStacks[rand];
        Tile newTile = Instantiate(tilePrefab);
        newTile.Initialize(randomSide.acceptedType, randomSide.color);
       
        StoreTile(newTile);
        StoreFloatingTile(floatingTile);
        
        if (FloatingTiles.Any(t => t.State == FloatingTileState.Waiting)) return;
        TileReference = PrepareTile(true);
    }

    protected override void OnTileLifted(Tile tile, FloatingTile floatingTile)
    {
        print($"Lift registered on {floatingTile.name} carrying {tile.name}");
    }

    protected override void OnTileReleased(Tile tile, FloatingTile floatingTile)
    {
        print($"Release registered on {floatingTile.name} carrying {tile?.name}");
        if (FloatingTiles.Any(t => t.State == FloatingTileState.Waiting)) return;
        if (Tiles.Count == 0) return;
        TileReference = PrepareTile(true);
    }

    public override void ResetFloatingTile(FloatingTile floatingTile)
    {
        print($"Resetting {floatingTile.name}...");
        StoreFloatingTile(floatingTile);
        if (!floatingTile.Cargo) return;
        StoreTile(floatingTile.Cargo);
        floatingTile.Cargo = null;
    }
}
