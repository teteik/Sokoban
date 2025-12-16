using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class SokobanGame : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private GameRenderer _renderer;
    private GameStateManager _stateManager; 

    public SokobanGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        _graphics.PreferredBackBufferWidth = 800;
        _graphics.PreferredBackBufferHeight = 600;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _renderer = new GameRenderer(_spriteBatch, GraphicsDevice);

        string levelsPath = Path.Combine(Content.RootDirectory, "Levels");
        var levelManager = new LevelManager(levelsPath);
        _stateManager = new GameStateManager(levelManager, _renderer);
    }

    protected override void Update(GameTime gameTime)
    {
        var currentKeyboard = Keyboard.GetState();

        if (currentKeyboard.IsKeyDown(Keys.Escape))
            Exit();

        _stateManager.Update(gameTime, currentKeyboard);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        var backgroundColor = (_stateManager.Current == GameStateManager.State.Won)
            ? Color.Green
            : Color.CornflowerBlue;

        GraphicsDevice.Clear(backgroundColor);
        _spriteBatch.Begin();

        _stateManager.Draw(); 

        _spriteBatch.End();
        base.Draw(gameTime);
    }
}