using UnityEngine;

public enum TileType
{
    Red,
    Green,
    Blue,
    Yellow,
    All,
    None
}
public class Tile : MonoBehaviour
{

    public int id;
    public static int ID;
    public TileType type;

    private SpriteRenderer _sprite;
    public FloatingTile Carrier { get; set; }

    public void Initialize(TileType tileType, Color color)
    {
        _sprite = GetComponent<SpriteRenderer>();

        type = tileType;
        _sprite.color = color;
        
        ID++;
        id = ID;
        name = $"Tile{id}({tileType})";
    }
    
    public void SetSortingOrder(int sortingOrder) => _sprite.sortingOrder = sortingOrder;


}
