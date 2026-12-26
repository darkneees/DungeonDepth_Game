namespace DungeonDepths.Core.World;

public class TileMap
{
    public int Width { get; }
    public int Height { get; }
    private readonly TileType[,] _tiles;

    public TileMap(int width, int height, TileType defaultTile = TileType.Floor)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Ширина карты должна быть больше нуля.");
        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Высота карты должна быть больше нуля.");

        Width = width;
        Height = height;
        _tiles = new TileType[width, height];
        Fill(defaultTile);
        
    }
    
    public void Fill(TileType tileType)
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                _tiles[x, y] = tileType;
            }
        }
    }

    public TileType this[int x, int y]
    {
        get
        {
            ValidateCoordinates(x, y);
            return _tiles[x, y];
        }

        set
        {
            ValidateCoordinates(x, y);
            _tiles[x, y] = value;
        }
    }

    private void ValidateCoordinates(int x, int y)
    {
        if (!(x >= 0 && x < Width && y >= 0 && y < Height))
        {
            throw new IndexOutOfRangeException($"Координаты ({x}, {y}) выходят за пределы карты {Width}x{Height}.");
        }
    }

    public bool IsWalkable(int x, int y)
    {
        TileType type = this[x, y];

        return type switch
        {
            TileType.Floor => true,
            TileType.Door => true,
            TileType.Wall => false,
            _ => false
        };
    }
}