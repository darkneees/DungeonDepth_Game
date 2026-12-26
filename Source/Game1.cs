using System;
using System.Collections.Generic;
using System.Linq;
using DungeonDepths.Core;
using DungeonDepths.Core.Entities;
using DungeonDepths.Core.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DungeonDepths_Game;

public class Game1 : Microsoft.Xna.Framework.Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    
    private const int TileSize = 32;
    private const int Width = 960;
    private const int Height = 640;
    private const int HealthBarWidth = 32;
    private const int HealthBarHeight = 5;
    private const int HealthBarOffset = 4;

    private static readonly TimeSpan AttackEffectDuration = TimeSpan.FromMilliseconds(150);
    private Texture2D _pixelTexture;
    private SpriteFont _font;

    private GameSession _gameSession;

    private KeyboardState _previousKeyboardState;
    
    private readonly Dictionary<Enemy, TimeSpan> _damagedEnemies = new();

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _graphics.PreferredBackBufferWidth = Width;
        _graphics.PreferredBackBufferHeight = Height;
        _graphics.ApplyChanges();

        _gameSession = new GameSession();
        _gameSession.Player.Damaged += OnPlayerDamaged;

        foreach (var e in _gameSession.Enemies)
        {
            e.Damaged += OnEnemyDamaged;
        }

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixelTexture = new Texture2D(GraphicsDevice, 1, 1);
        _pixelTexture.SetData(new[] { Color.White });
        _font = Content.Load<SpriteFont>("Font");
    }

    protected override void Update(GameTime gameTime)
    {

        KeyboardState currentKeyboardState = Keyboard.GetState();
        
        HandleGlobalInput(currentKeyboardState);

        switch (_gameSession.State)
        {
            case GameState.Playing:
                UpdatePlaying(currentKeyboardState, gameTime);
                break;
            case GameState.Paused:
                UpdatePaused(currentKeyboardState);
                break;
            case GameState.GameOver:
                UpdateGameOver(currentKeyboardState);
                break;
            
        }

        _previousKeyboardState = currentKeyboardState;

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        
        _spriteBatch.Begin();

        for (int x = 0; x < _gameSession.TileMap.Width; x++)
        {
            for (int y = 0; y < _gameSession.TileMap.Height; y++)
            {
                TileType tile = _gameSession.TileMap[x, y];

                DrawTile(tile, x, y);
            }
        }
        
        foreach (Enemy enemy in _gameSession.Enemies)
        {
            DrawEnemy(enemy);
            DrawEnemyHealthBar(enemy);
        }
        
        DrawPlayer();
        DrawPlayerHealthBar();

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private void DrawTile(TileType tile, int x, int y)
    {
        Color tint = tile switch
        {
            TileType.Floor => Color.DarkGray,
            TileType.Wall => Color.LightGray,
            TileType.Door => Color.SaddleBrown,
            _ => Color.White
        };
        
        Rectangle destinationRect = new Rectangle(
            x * TileSize,
            y * TileSize,
            TileSize,
            TileSize
        );
        
        _spriteBatch.Draw(_pixelTexture, destinationRect, tint);
    }

    private void DrawPlayer()
    {
        Rectangle destinationRect = new Rectangle(
            _gameSession.Player.X * TileSize,
            _gameSession.Player.Y * TileSize,
            TileSize,
            TileSize);

        _spriteBatch.Draw(
            _pixelTexture,
            destinationRect,
            Color.Aqua);
        
        string text = $"{_gameSession.Player.Health}/{_gameSession.Player.MaxHealth}";
        Vector2 textSize = _font.MeasureString(text);
        
        _spriteBatch.DrawString(
            _font,
            text,
            new Vector2(
                _gameSession.Player.X * TileSize + (TileSize - textSize.X) / 2,
                _gameSession.Player.Y * TileSize - textSize.Y - 4),
            Color.White);
    }

    private void DrawEnemy(Enemy enemy)
    {
        Rectangle destinationRect = new Rectangle(
            enemy.X * TileSize,
            enemy.Y * TileSize,
            TileSize,
            TileSize);

        _spriteBatch.Draw(
            _pixelTexture,
            destinationRect,
            _damagedEnemies.ContainsKey(enemy) ? Color.Red : Color.Green);
        
        string text = $"{enemy.Health}/{enemy.MaxHealth}";
        Vector2 textSize = _font.MeasureString(text);
        
        _spriteBatch.DrawString(
            _font,
            text,
            new Vector2(
                enemy.X * TileSize + (TileSize - textSize.X) / 2,
                enemy.Y * TileSize - textSize.Y - 4),
            Color.White);
    }
    
    private void DrawPlayerHealthBar()
    {
        int width = (int) (HealthBarWidth * ((float)_gameSession.Player.Health / _gameSession.Player.MaxHealth));
        
        Rectangle healthBarGreen = new Rectangle(
            _gameSession.Player.X * TileSize,
            (_gameSession.Player.Y * TileSize) - HealthBarOffset,
            width,
            HealthBarHeight);
        
        Rectangle healthBarRed = new Rectangle(
            _gameSession.Player.X * TileSize,
            (_gameSession.Player.Y * TileSize) - HealthBarOffset,
            HealthBarWidth,
            HealthBarHeight);
        
        _spriteBatch.Draw(
            _pixelTexture,
            healthBarRed,
            Color.Red);
        
        _spriteBatch.Draw(
            _pixelTexture,
            healthBarGreen,
            Color.Green);
    }

    private void DrawEnemyHealthBar(Enemy enemy)
    {
        int width = (int) (HealthBarWidth * ((float)enemy.Health / enemy.MaxHealth));
        
        Rectangle healthBarGreen = new Rectangle(
            enemy.X * TileSize,
            (enemy.Y * TileSize) - HealthBarOffset,
            width,
            HealthBarHeight);
        
        Rectangle healthBarRed = new Rectangle(
            enemy.X * TileSize,
            (enemy.Y * TileSize) - HealthBarOffset,
            HealthBarWidth,
            HealthBarHeight);
        
        _spriteBatch.Draw(
            _pixelTexture,
            healthBarRed,
            Color.Red);
        
        _spriteBatch.Draw(
            _pixelTexture,
            healthBarGreen,
            Color.Green);
    }
    
    
    private void HandleGlobalInput(KeyboardState currentKeyboardState)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || currentKeyboardState.IsKeyDown(Keys.Escape))
            Exit();
#endif

        if (currentKeyboardState.IsKeyDown(Keys.P) && _previousKeyboardState.IsKeyUp(Keys.P))
        {
            _gameSession.TogglePause();
        }
    }

    private void UpdatePlaying(KeyboardState currentKeyboardState, GameTime gameTime)
    {
        if (currentKeyboardState.IsKeyDown(Keys.F1) && _previousKeyboardState.IsKeyUp(Keys.F1))
        {
            _gameSession.Player.TakeDamage(15);
        }

        if (currentKeyboardState.IsKeyDown(Keys.F2) && _previousKeyboardState.IsKeyUp(Keys.F2))
        {
            _gameSession.Player.Attack(_gameSession.Enemies, gameTime.TotalGameTime);
        }
        
        if ((currentKeyboardState.IsKeyDown(Keys.W) && _previousKeyboardState.IsKeyUp(Keys.W)) ||
            (currentKeyboardState.IsKeyDown(Keys.Up) && _previousKeyboardState.IsKeyUp(Keys.Up)))
        {
            _gameSession.Player.Move(Direction.Up, _gameSession.TileMap);
        }
        
        else if ((currentKeyboardState.IsKeyDown(Keys.S) && _previousKeyboardState.IsKeyUp(Keys.S)) ||
                 (currentKeyboardState.IsKeyDown(Keys.Down) && _previousKeyboardState.IsKeyUp(Keys.Down)))
        {
            _gameSession.Player.Move(Direction.Down, _gameSession.TileMap);
        }
        
        else if ((currentKeyboardState.IsKeyDown(Keys.A) && _previousKeyboardState.IsKeyUp(Keys.A)) ||
                 (currentKeyboardState.IsKeyDown(Keys.Left) && _previousKeyboardState.IsKeyUp(Keys.Left)))
        {
            _gameSession.Player.Move(Direction.Left, _gameSession.TileMap);
        }
        
        else if ((currentKeyboardState.IsKeyDown(Keys.D) && _previousKeyboardState.IsKeyUp(Keys.D)) ||
                 (currentKeyboardState.IsKeyDown(Keys.Right) && _previousKeyboardState.IsKeyUp(Keys.Right)))
        {
            _gameSession.Player.Move(Direction.Right, _gameSession.TileMap);
        }
        UpdateEnemyEffects(gameTime);
        _gameSession.Update(gameTime.TotalGameTime);
        
    }

    private void UpdatePaused(KeyboardState currentKeyboardState) {}
    private void UpdateGameOver(KeyboardState currentKeyboardState) {}

    private void OnPlayerDamaged(int damage)
    {
        Console.WriteLine(
            $"Игрок получил {damage} урона. Осталось здоровья: {_gameSession.Player.Health}");
    }

    private void OnEnemyDamaged(Enemy enemy)
    {
        _damagedEnemies[enemy] = AttackEffectDuration;
    }
    
    private void UpdateEnemyEffects(GameTime gameTime)
    {
        foreach (var enemy in _damagedEnemies.Keys.ToList())
        {
            TimeSpan remaining = _damagedEnemies[enemy] - gameTime.ElapsedGameTime;

            if (remaining <= TimeSpan.Zero)
                _damagedEnemies.Remove(enemy);
            else
                _damagedEnemies[enemy] = remaining;
        }
    }
}
