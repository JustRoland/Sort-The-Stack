using System.Collections.Generic;
using UnityEngine;
using System.Linq;



public abstract class MiddleStackBase : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] protected Tile tilePrefab;
    [SerializeField] protected FloatingTile floatingTilePrefab;
    protected Tile TileReference;
    
    [Header("Settings")]
    [SerializeField] protected Vector3 stackedTileOffset = new (0,0.08f,0);
    protected readonly List<FloatingTile> FloatingTiles = new();
    protected readonly List<Tile> Tiles = new();
    protected SideStack[] SideStacks;

    private void Awake()
    {
        SideStacks = FindObjectsByType<SideStack>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    protected void OnEnable()
    {
        foreach (var side in SideStacks)
        {
            side.AcceptTile.AddListener(OnTileAccepted);
            side.RejectTile.AddListener(OnTileRejected);
        }

    }
    protected void OnDisable()
    {
        foreach (var side in SideStacks)
        {
            side.AcceptTile.RemoveListener(OnTileAccepted);
            side.RejectTile.RemoveListener(OnTileRejected);
        }
        
        print($"{name} was disabled, disposing of floating tiles:");
        FloatingTiles.ForEach(ft => { 
            print($"Destroyed {ft.name}.");
            ft.ReleaseEvent.RemoveListener(OnTileReleased); 
            ft.LiftEvent.RemoveListener(OnTileLifted); 
            Destroy(ft.gameObject); 
        });
    }

    protected abstract void OnTileAccepted(Tile tile, FloatingTile floatingTile);
    protected abstract void OnTileRejected(Tile tile, FloatingTile floatingTile);
    protected abstract void OnTileLifted(Tile tile, FloatingTile floatingTile);
    protected abstract void OnTileReleased(Tile tile, FloatingTile floatingTile);


    protected FloatingTile GetFloatingTile(Vector3 position, bool interactable)
    {
        var ft = FloatingTiles.FirstOrDefault(ft => ft.Collisions.Value == false);
        
        var tileStateMessage = interactable?"active":"inactive";
        var message = $"{name} is asking for an {tileStateMessage} floating tile. ";
        
        if (ft == null)
        {
            ft = Instantiate(floatingTilePrefab);
            FloatingTiles.Add(ft);
            message += "Instantiating new one. ";
        }
        
        ft.Initialize(this);
        ft.ResetFloatingTile(position, FloatingTileState.Waiting, message);
        ft.transform.rotation = Quaternion.Euler(0, 0, 0);
        ft.Collisions.Value = interactable;
        ft.LiftEvent.AddListener(OnTileLifted);
        ft.ReleaseEvent.AddListener(OnTileReleased);
        
        return ft;
    }

    public abstract void ResetFloatingTile(FloatingTile floatingTile);

    protected void StoreFloatingTile(FloatingTile floatingTile)
    {
        floatingTile.Collisions.Value = false;
        
        floatingTile.ResetFloatingTile(transform.position, FloatingTileState.Stored,$"{floatingTile.name} was moved back to storage"); // SORT OUT RESET CALLS
        
    }

    protected void StoreTile(Tile tile)
    {
        print($"{tile.name} was moved back to storage");
        //put tile back into the stack
        tile.transform.parent = transform;
        tile.transform.localPosition = Vector3.zero;
        tile.transform.rotation = Quaternion.Euler(0,0,0);
        tile.Carrier = null;
        if (Tiles.Contains(tile)) Tiles.Remove(tile);
        Tiles.Insert(0, tile);

        var msg = "Tiles:\n";
        
        //adjust all tile positions
        for (int i = 0; i < Tiles.Count; i++)
        {
            var t = Tiles[i];
            if (!t.Carrier) t.transform.localPosition = stackedTileOffset * i;
            else if (t.Carrier.State != FloatingTileState.Moving) t.Carrier.transform.position = transform.position + stackedTileOffset * (i * transform.localScale.y); // WORKAROUND TO FIX LINEUP ISSUES SINCE FLOATING TILE IS NOT A CHILD OBJECT
            t.SetSortingOrder(i + 1);

            
            var addMsg = t.Carrier?$", {t.Carrier}, {t.Carrier.State}":"";
            msg += $"   {i}. {t.name} - {t.transform.position} {addMsg}\n";
        }
        
        print(msg);
    }

    protected abstract Tile PrepareTile(bool interactable);

}
