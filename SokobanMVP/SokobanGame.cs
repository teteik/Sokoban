using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class SokobanGame : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private KeyboardState _previousKeyboardState;
    private Model _model;
    private LevelManager _levelManager;
    private int _selectedLevelIndex;
    private GameRenderer _renderer;

    private enum GameState { LevelSelect, Playing, Won }
    private GameState _currentState = GameState.LevelSelect;

    public SokobanGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        _graphics.PreferredBackBufferWidth = 800;
        _graphics.PreferredBackBufferHeight = 600;
    }

    protected override void Initialize()
    {
        string levelsPath = Path.Combine(Content.RootDirectory, "Levels");
        _levelManager = new LevelManager(levelsPath);
        base.Initialize();
    }

    private void LoadCurrentLevel()
    {
        var tileMap = _levelManager.GetCurrentLevel();
        _model = new Model(tileMap);
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        //_renderer = new GameRenderer(_spriteBatch, GraphicsDevice);
        _renderer = new GameRenderer(_spriteBatch, GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        var current = Keyboard.GetState();

        if (current.IsKeyDown(Keys.Escape))
            Exit();

        if (current.IsKeyDown(Keys.M) && _previousKeyboardState.IsKeyUp(Keys.M))
        {
            _currentState = GameState.LevelSelect;
        }

        switch (_currentState)
        {
            case GameState.LevelSelect:
                HandleLevelSelectInput(current);
                break;

            case GameState.Playing:
                HandleGameInput(current);
                if (_model != null && _model.HasWon)
                    _currentState = GameState.Won;
                break;

            case GameState.Won:
                if (current.IsKeyDown(Keys.Enter) && _previousKeyboardState.IsKeyUp(Keys.Enter))
                    _currentState = GameState.LevelSelect;
                break;
        }

        _previousKeyboardState = current;
        base.Update(gameTime);
    }

    private void HandleLevelSelectInput(KeyboardState current)
    {
        if (_levelManager.TotalLevels == 0) return;

        if (current.IsKeyDown(Keys.Down) && _previousKeyboardState.IsKeyUp(Keys.Down))
            _selectedLevelIndex = (_selectedLevelIndex + 1) % _levelManager.TotalLevels;
        else if (current.IsKeyDown(Keys.Up) && _previousKeyboardState.IsKeyUp(Keys.Up))
            _selectedLevelIndex = (_selectedLevelIndex - 1 + _levelManager.TotalLevels) % _levelManager.TotalLevels;
        else if (current.IsKeyDown(Keys.Enter) && _previousKeyboardState.IsKeyUp(Keys.Enter))
        {
            _levelManager.SelectLevel(_selectedLevelIndex);
            LoadCurrentLevel();
            _currentState = GameState.Playing;
        }
    }

    private void HandleGameInput(KeyboardState current)
    {
        if (_model == null) return;

        if (current.IsKeyDown(Keys.R) && _previousKeyboardState.IsKeyUp(Keys.R))
        {
            LoadCurrentLevel();
            return;
        }
        if (current.IsKeyDown(Keys.U) && _previousKeyboardState.IsKeyUp(Keys.U))
        {
            _model.Undo();
            return;
        }

        if (current.IsKeyDown(Keys.Up) && _previousKeyboardState.IsKeyUp(Keys.Up))
            _model.Move(new Point(0, -1));
        else if (current.IsKeyDown(Keys.Down) && _previousKeyboardState.IsKeyUp(Keys.Down))
            _model.Move(new Point(0, 1));
        else if (current.IsKeyDown(Keys.Left) && _previousKeyboardState.IsKeyUp(Keys.Left))
            _model.Move(new Point(-1, 0));
        else if (current.IsKeyDown(Keys.Right) && _previousKeyboardState.IsKeyUp(Keys.Right))
            _model.Move(new Point(1, 0));
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(_currentState == GameState.Won ? new Color(0, 30, 0) : Color.CornflowerBlue);
        _spriteBatch.Begin();

        switch (_currentState)
        {
            case GameState.LevelSelect:
                _renderer.DrawLevelSelect(_levelManager, _selectedLevelIndex);
                break;
            case GameState.Playing:
            case GameState.Won:
                _renderer.DrawGame(_model, _levelManager.CurrentLevelNumber, _model?.HasWon == true);
                break;
        }

        _spriteBatch.End();
        base.Draw(gameTime);
    }
}