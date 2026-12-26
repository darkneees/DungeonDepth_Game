using DungeonDepths.Core.Entities;
using DungeonDepths.Core.World;

namespace DungeonDepths.Core;

public class GameSession
{
    private const int MapWidth = 30;
    private const int MapHeight = 20;
    
    public Player Player { get; }
    public TileMap TileMap { get; }
    public GameState State { get; private set; }
    private readonly List<Enemy> _enemies = new();
    public IReadOnlyList<Enemy> Enemies => _enemies;
    

    public GameSession()
    {
        TileMap = new TileMap(
            width: MapWidth,
            height: MapHeight,
            defaultTile: TileType.Floor);
        
        for (int x = 0; x < TileMap.Width; x++)
        {
            TileMap[x, 0] = TileType.Wall;
            TileMap[x, TileMap.Height - 1] = TileType.Wall;
            
        }
        // Отрисовка стен
        for (int y = 0; y < TileMap.Height; y++)
        {
            TileMap[0, y] = TileType.Wall;
            TileMap[TileMap.Width - 1, y] = TileType.Wall;
        }
        // Дверь
        TileMap[20, 10] = TileType.Door;
        
        // Коллона по середине
        TileMap[15, 10] = TileType.Wall;
        TileMap[15, 9] = TileType.Wall;
        TileMap[14, 10] = TileType.Wall;
        TileMap[14, 9] = TileType.Wall;

        Player = new Player(5, 5);
        Player.Died += OnPlayerDied;

        State = GameState.Playing;

        _enemies.Add(new Enemy(6, 6));
        _enemies.Add(new Enemy(10, 10));
        
        foreach (var enemy in Enemies)
        {
            enemy.Died += OnEnemyDie;
        }
    }
    
    public void TogglePause()
    {
        if (State == GameState.Playing)
        {
            State = GameState.Paused;
        }
        else if (State == GameState.Paused)
        {
            State = GameState.Playing;
        }
    }

    public void Update(TimeSpan totalGameTime)
    {
        foreach (var enemy in Enemies)
        {
            enemy.Attack(Player, totalGameTime);
        }
    }
    
    private void OnPlayerDied()
    {
        State = GameState.GameOver;
    }

    private void OnEnemyDie(Enemy currentEnemy)
    {
        _enemies.Remove(currentEnemy);
    }
    
    private void OnPlayAttack(Enemy enemy)
    {
        
    }
}