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
    private Texture2D _pixelTexture;
    private TileMap _tileMap;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _graphics.PreferredBackBufferWidth = 960;
        _graphics.PreferredBackBufferHeight = 640;
        _graphics.ApplyChanges();

        _tileMap = new TileMap(width: 960, height: 640, defaultTile: TileType.Floor);

        // Отрисовка стен
        for (int x = 0; x < 960 / 32; x++)
        {
            _tileMap[x, 0] = TileType.Wall;
            _tileMap[x, 19] = TileType.Wall;
            
        }
        // Отрисовка стен
        for (int y = 0; y < 640 / 32; y++)
        {
            _tileMap[0, y] = TileType.Wall;
            _tileMap[29, y] = TileType.Wall;
        }
        // Дверь
        _tileMap[24, 0] = TileType.Door;
        
        // Коллона по середине
        _tileMap[15, 10] = TileType.Wall;
        _tileMap[15, 9] = TileType.Wall;
        _tileMap[14, 10] = TileType.Wall;
        _tileMap[14, 9] = TileType.Wall;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixelTexture = new Texture2D(GraphicsDevice, 1, 1);
        _pixelTexture.SetData(new[] { Color.White });
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        
        _spriteBatch.Begin();

        for (int x = 0; x < _tileMap.Width; x++)
        {
            for (int y = 0; y < _tileMap.Height; y++)
            {
                TileType tile = _tileMap[x, y];
                Vector2 position = new Vector2(x * TileSize, y * TileSize);

                DrawTile(tile, x, y);
            }
        }
        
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
}
