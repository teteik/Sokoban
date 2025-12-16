using System;

public class Model
{
    private Tile[,] _map;
    private Point _playerPosition;
    private int _totalTargets;
    private int _boxesOnTargets;

    private readonly System.Collections.Generic.Stack<GameState> _undoStack = new();

    public bool HasWon => _totalTargets == _boxesOnTargets;
    public Tile[,] Map => _map;
    public Point PlayerPosition => _playerPosition;
    public bool CanUndo => _undoStack.Count > 0;

    public Model(Tile[,] initialMap)
    {
        if (initialMap == null || initialMap.GetLength(0) == 0 || initialMap.GetLength(1) == 0)
            throw new ArgumentException("Map must be non-empty.");

        _map = (Tile[,])initialMap.Clone();
        _totalTargets = 0;
        _boxesOnTargets = 0;
        _playerPosition = new Point(-1, -1);

        InitializeFromMap();
    }

    private void InitializeFromMap()
    {
        for (int y = 0; y < _map.GetLength(0); y++)
            for (int x = 0; x < _map.GetLength(1); x++)
                ProcessTileAt(new Point(x, y));

        if (_playerPosition.X == -1)
            throw new ArgumentException("Player not found on the map.");
    }

    private void ProcessTileAt(Point pos)
    {
        Tile tile = _map[pos.Y, pos.X];
        switch (tile)
        {
            case Tile.Player:
                if (_playerPosition.X != -1)
                    throw new ArgumentException("Map must contain exactly one player.");
                _playerPosition = pos;
                SetTileAt(pos, Tile.Empty);
                break;
            case Tile.Target:
                _totalTargets++;
                break;
            case Tile.BoxOnTarget:
                _totalTargets++;
                _boxesOnTargets++;
                break;
        }
    }

    public void Move(Point dir)
    {
        if (Math.Abs(dir.X) + Math.Abs(dir.Y) != 1)
            return;

        _undoStack.Push(CaptureState());  

        Point newPos = new Point(_playerPosition.X + dir.X, _playerPosition.Y + dir.Y);
        if (!IsInBounds(newPos))
        {
            _undoStack.Pop(); 
            return;
        }

        Tile nextTile = GetTileAt(newPos);
        if (nextTile == Tile.Wall)
        {
            _undoStack.Pop();
            return;
        }

        if (nextTile == Tile.Box || nextTile == Tile.BoxOnTarget)
        {
            if (!TryPushBox(newPos, dir))
            {
                _undoStack.Pop();
                return;
            }
        }

        _playerPosition = newPos;
    }

    public void Undo()
    {
        if (_undoStack.Count == 0) return;
        RestoreState(_undoStack.Pop());
    }

    private bool TryPushBox(Point boxPos, Point dir)
    {
        Point targetPos = new Point(boxPos.X + dir.X, boxPos.Y + dir.Y);
        if (!IsInBounds(targetPos))
            return false;

        Tile currentBoxTile = GetTileAt(boxPos);
        Tile targetTile = GetTileAt(targetPos);

        if (targetTile == Tile.Wall || targetTile == Tile.Box || targetTile == Tile.BoxOnTarget)
            return false;

        bool wasOnTarget = (currentBoxTile == Tile.BoxOnTarget);
        SetTileAt(boxPos, wasOnTarget ? Tile.Target : Tile.Empty);

        bool willLandOnTarget = (targetTile == Tile.Target);
        SetTileAt(targetPos, willLandOnTarget ? Tile.BoxOnTarget : Tile.Box);

        if (wasOnTarget) _boxesOnTargets--;
        if (willLandOnTarget) _boxesOnTargets++;

        return true;
    }

    private void SetTileAt(Point p, Tile tile)
    {
        if (IsInBounds(p))
            _map[p.Y, p.X] = tile;
    }

    private bool IsInBounds(Point p)
    {
        return p.X >= 0 && p.X < _map.GetLength(1) &&
               p.Y >= 0 && p.Y < _map.GetLength(0);
    }

    private Tile GetTileAt(Point p) => IsInBounds(p) ? _map[p.Y, p.X] : Tile.Wall;

    private GameState CaptureState()
    {
        var clonedMap = (Tile[,])_map.Clone();
        return new GameState(clonedMap, _playerPosition, _boxesOnTargets);
    }

    private void RestoreState(GameState state)
    {
        _map = state.Map;
        _playerPosition = state.PlayerPosition;
        _boxesOnTargets = state.BoxesOnTargets;
    }
}

public readonly record struct GameState(
    Tile[,] Map,
    Point PlayerPosition,
    int BoxesOnTargets
);

public struct Point
{
    public int X { get; }
    public int Y { get; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public enum Tile
{
    Empty,
    Wall,
    Box,
    Target,
    BoxOnTarget,
    Player
}