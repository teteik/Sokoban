using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

public class GameStateManager
{
    public enum State { LevelSelect, Playing, Won }
    public State Current { get; private set; } = State.LevelSelect;

    private readonly LevelManager _levelManager;
    private Model _model;
    private int _selectedLevelIndex;
    private readonly GameRenderer _renderer;
    private KeyboardState _previousKeyboardState;

    public GameStateManager(LevelManager levelManager, GameRenderer renderer)
    {
        _levelManager = levelManager;
        _renderer = renderer;
    }

    public void LoadLevel(int index)
    {
        _levelManager.SelectLevel(index);
        _model = new Model(_levelManager.GetCurrentLevel());
        Current = State.Playing;
    }

    public void Update(GameTime gameTime, KeyboardState current)
    {
        switch (Current)
        {
            case State.LevelSelect:
                HandleLevelSelect(current);
                break;
            case State.Playing:
                HandlePlaying(current);
                if (_model?.HasWon == true)
                    Current = State.Won;
                break;
            case State.Won:
                if (current.IsKeyDown(Keys.Enter) && _previousKeyboardState.IsKeyUp(Keys.Enter))
                    Current = State.LevelSelect;
                break;
        }

        _previousKeyboardState = current;
    }

    public void Draw()
    {
        switch (Current)
        {
            case State.LevelSelect:
                _renderer.DrawLevelSelect(_levelManager, _selectedLevelIndex);
                break;
            case State.Playing:
            case State.Won:
                _renderer.DrawGame(_model, _levelManager.CurrentLevelNumber, _model?.HasWon == true);
                break;
        }
    }

    private void HandleLevelSelect(KeyboardState current)
    {
        if (_levelManager.TotalLevels == 0) return;

        if (current.IsKeyDown(Keys.Down) && _previousKeyboardState.IsKeyUp(Keys.Down))
        {
            _selectedLevelIndex = (_selectedLevelIndex + 1) % _levelManager.TotalLevels;
        }
        else if (current.IsKeyDown(Keys.Up) && _previousKeyboardState.IsKeyUp(Keys.Up))
        {
            _selectedLevelIndex = (_selectedLevelIndex - 1 + _levelManager.TotalLevels) % _levelManager.TotalLevels;
        }
        else if (current.IsKeyDown(Keys.Enter) && _previousKeyboardState.IsKeyUp(Keys.Enter))
        {
            LoadLevel(_selectedLevelIndex);
        }
    }

    private void HandlePlaying(KeyboardState current)
    {
        if (_model == null) return;

        if (current.IsKeyDown(Keys.R) && _previousKeyboardState.IsKeyUp(Keys.R))
        {
            LoadLevel(_selectedLevelIndex);
            return;
        }

        if (current.IsKeyDown(Keys.M) && _previousKeyboardState.IsKeyUp(Keys.M))
        {
            Current = State.LevelSelect;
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
}