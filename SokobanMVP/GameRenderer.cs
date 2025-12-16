using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class GameRenderer
{
    private readonly SpriteBatch _spriteBatch;
    private readonly GraphicsDevice _graphicsDevice;
    private readonly Texture2D _wallTex, _floorTex, _playerTex, _boxTex, _targetTex;

    public GameRenderer(SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
        _spriteBatch = spriteBatch;
        _graphicsDevice = graphicsDevice;

        _wallTex = LoadTextureFromFile("Content/wall.png");
        _floorTex = LoadTextureFromFile("Content/ground.png");
        _playerTex = LoadTextureFromFile("Content/player.png");
        _boxTex = LoadTextureFromFile("Content/box.png");
        _targetTex = LoadTextureFromFile("Content/target.png");
    }

    private Texture2D LoadTextureFromFile(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        return Texture2D.FromStream(_graphicsDevice, stream);
    }

    private Texture2D CreateColorTexture(Color c)
    {
        var tex = new Texture2D(_graphicsDevice, 1, 1);
        tex.SetData(new[] { c });
        return tex;
    }

    public void DrawGame(Model model, int levelNumber, bool hasWon)
    {
        int tileSize = 64;
        var mapData = model.Map;
        int rows = mapData.GetLength(0);
        int cols = mapData.GetLength(1);

        int fieldWidth = cols * tileSize;
        int fieldHeight = rows * tileSize;
        int offsetX = Math.Max(0, (_graphicsDevice.Viewport.Width - fieldWidth) / 2);
        int offsetY = Math.Max(0, (_graphicsDevice.Viewport.Height - fieldHeight) / 2);

        DrawBackground(mapData, rows, cols, tileSize, offsetX, offsetY);
        DrawWallsAndTargets(mapData, rows, cols, tileSize, offsetX, offsetY);
        DrawBoxes(mapData, rows, cols, tileSize, offsetX, offsetY);
        DrawPlayer(model.PlayerPosition, tileSize, offsetX, offsetY);
        DrawGameUI(levelNumber, hasWon);
    }

    private void DrawBackground(Tile[,] mapData, int rows, int cols, int tileSize, int offsetX, int offsetY)
    {
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
                _spriteBatch.Draw(_floorTex, new Rectangle(x * tileSize + offsetX, y * tileSize + offsetY, tileSize, tileSize), Color.White);
    }

    private void DrawWallsAndTargets(Tile[,] mapData, int rows, int cols, int tileSize, int offsetX, int offsetY)
    {
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                var tile = mapData[y, x];
                Texture2D tex = tile switch
                {
                    Tile.Wall => _wallTex,
                    Tile.Target => _targetTex,
                    _ => null
                };

                if (tex != null)
                    _spriteBatch.Draw(tex, new Rectangle(x * tileSize + offsetX, y * tileSize + offsetY, tileSize, tileSize), Color.White);
            }
    }

    private void DrawBoxes(Tile[,] mapData, int rows, int cols, int tileSize, int offsetX, int offsetY)
    {
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                var tile = mapData[y, x];
                if (tile == Tile.Box || tile == Tile.BoxOnTarget)
                    _spriteBatch.Draw(_boxTex, new Rectangle(x * tileSize + offsetX, y * tileSize + offsetY, tileSize, tileSize), Color.White);
            }
    }

    private void DrawPlayer(Point position, int tileSize, int offsetX, int offsetY)
    {
        _spriteBatch.Draw(_playerTex, new Rectangle(position.X * tileSize + offsetX, position.Y * tileSize + offsetY, tileSize, tileSize), Color.White);
    }

    private void DrawGameUI(int levelNumber, bool hasWon)
    {
        PixelFont.DrawText(_spriteBatch, _graphicsDevice, $"Level: {levelNumber}", new Vector2(10, 10), Color.White);

        if (hasWon)
        {
            _spriteBatch.Draw(CreateColorTexture(Color.Black * 0.5f), new Rectangle(200, 200, 400, 200), Color.White);
            PixelFont.DrawText(_spriteBatch, _graphicsDevice, "YOU WIN!", new Vector2(330, 240), Color.White, 3);
            PixelFont.DrawText(_spriteBatch, _graphicsDevice, "Press ENTER to return to menu", new Vector2(220, 290), Color.White, 2);
        }
        else
        {
            PixelFont.DrawText(_spriteBatch, _graphicsDevice, "R: Restart    M: Menu    ESC: Quit    U: cancel the move",
                new Vector2(10, _graphicsDevice.Viewport.Height - 20), Color.White, 2);
        }
    }

    public void DrawLevelSelect(LevelManager manager, int selectedLevelIndex)
    {
        if (manager.TotalLevels == 0)
        {
            PixelFont.DrawText(_spriteBatch, _graphicsDevice, "No levels found!", new Vector2(250, 250), Color.Red, 2);
            PixelFont.DrawText(_spriteBatch, _graphicsDevice, "Put levels in Content/Levels/", new Vector2(200, 280), Color.Red, 2);
            return;
        }

        DrawLevelSelectBackground();
        PixelFont.DrawText(_spriteBatch, _graphicsDevice, "SELECT LEVEL", new Vector2(280, 130), Color.White, 3);

        const int maxVisible = 6;
        int startIndex = Math.Max(0, Math.Min(selectedLevelIndex - maxVisible / 2, manager.TotalLevels - maxVisible));
        int endIndex = Math.Min(startIndex + maxVisible, manager.TotalLevels);

        DrawLevelList(manager, selectedLevelIndex, startIndex, endIndex, maxVisible);
        DrawLevelSelectInstructions(maxVisible);
    }

    private void DrawLevelSelectBackground()
    {
        _spriteBatch.Draw(CreateColorTexture(Color.Black * 0.6f), new Rectangle(150, 100, 500, 400), Color.White);
    }

    private void DrawLevelList(LevelManager manager, int selectedLevelIndex, int startIndex, int endIndex, int maxVisible)
    {
        for (int i = startIndex; i < endIndex; i++)
        {
            Color color = (i == selectedLevelIndex) ? Color.Yellow : Color.White;
            PixelFont.DrawText(_spriteBatch, _graphicsDevice, $"Level {i + 1}", new Vector2(320, 190 + (i - startIndex) * 35), color, 2);
        }
    }

    private void DrawLevelSelectInstructions(int maxVisible)
    {
        PixelFont.DrawText(_spriteBatch, _graphicsDevice, "UP/DOWN: Choose", new Vector2(280, 190 + maxVisible * 35 + 10), Color.Gray, 2);
        PixelFont.DrawText(_spriteBatch, _graphicsDevice, "ENTER: Start", new Vector2(300, 190 + maxVisible * 35 + 30), Color.Gray, 2);
        PixelFont.DrawText(_spriteBatch, _graphicsDevice, "ESC: Quit", new Vector2(320, 190 + maxVisible * 35 + 50), Color.Gray, 2);
    }
}