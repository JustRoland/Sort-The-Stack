using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

public class SideStack : MonoBehaviour
{
    private static int SideStackID;
    private int ID;

    public bool stackEnabled = true;
    public TileType acceptedType;
    public Color color;
    [SerializeField] private int _showThisManyTiles;
    [SerializeField] private Vector3 _tileOffset;
    [SerializeField] private bool _alwaysTargetTheTop;
    [SerializeField] private float _detectionRadiusFromCenter;

    private SpriteRenderer _spriteRenderer;
    private StackTarget _stackTarget;

    public UnityEvent<Tile, FloatingTile> AcceptTile;
    public UnityEvent<Tile, FloatingTile> RejectTile;

    private List<Tile> _tiles = new();

    [SerializeField] private bool debug;

    public StackTarget StackTarget { get => _stackTarget; }

    private void Awake()
    {
        ID = SideStackID++;
        name = name + " " + ID;

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _spriteRenderer.color = color;
        _stackTarget = GetComponentInChildren<StackTarget>();
        _stackTarget.name = _stackTarget.name + " " + ID;
        _stackTarget.SetSide(this);
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        print($"{name} detected a collision with {other.name}");
        if (other.TryGetComponent(out FloatingTile floatingTile))
        {
            var receivedTile = floatingTile.GetComponentInChildren<Tile>();

            if (receivedTile.type == acceptedType || receivedTile.type == TileType.All)
            {
                OnTileAccepted(receivedTile, floatingTile);
            }
            else
            {
                OnTileRejected(receivedTile, floatingTile);
            }
            
        }
        
        
    }

    // private void FixedUpdate()
    // {
    //     var distance = Vector3.Distance(_floatingTile.transform.position, _stackTarget.transform.position);
    //
    //     if (distance > _detectionRadiusFromCenter) return;
    //
    //     Tile tile = _floatingTile.GetComponentInChildren<Tile>();
    //
    //     if (tile == null) return;
    //
    //     if (debug) print($"<b>Tile data</b> - ID: {tile.id} type: {tile.type}."); 
    //
    //     if (tile.type == acceptedType || tile.type == TileType.All)
    //     {
    //         OnTileAccepted();
    //     }
    //     else
    //     {
    //         OnTileRejected();
    //     }
    // }

    void OnTileAccepted(Tile tile, FloatingTile floatingTile)
    {
        _tiles.Insert(0, tile);
        tile.transform.position = transform.position;
        tile.transform.rotation = Quaternion.identity;
        tile.gameObject.transform.SetParent(transform, true);
        tile.transform.localPosition += _tileOffset * (_tiles.Count - 1);
        tile.transform.localScale = Vector3.one;
        if (_alwaysTargetTheTop) _stackTarget.transform.localPosition += _tileOffset;
        tile.GetComponent<SpriteRenderer>().sortingOrder = _tiles.Count + 1;
        var particle = tile.GetComponentInChildren<ParticleSystem>();
        particle.GetComponent<Renderer>().sortingOrder = _tiles.Count;
        particle.transform.localScale = new Vector3(250, 250, 250);
        particle.Play();
        

        if (debug) print($"Tile {tile.type} accepted.");

        AcceptTile.Invoke(tile, floatingTile);
    }

    void OnTileRejected(Tile tile, FloatingTile floatingTile)
    {
        if (debug) print($"Tile rejected.");

        Destroy(tile.gameObject);
        RejectTile.Invoke(tile, floatingTile);
    }


}
