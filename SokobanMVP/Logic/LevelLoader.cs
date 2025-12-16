using System;
using System.IO;

public static class LevelLoader
{
    public static Tile[,] LoadLevel(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Level file not found: {filePath}");

        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0)
            throw new ArgumentException("Level file is empty");

        int width = 0;
        foreach (var line in lines)
            if (line.Length > width) width = line.Length;

        int height = lines.Length;
        var map = new Tile[height, width];

        for (int y = 0; y < height; y++)
        {
            string line = lines[y].PadRight(width);
            for (int x = 0; x < width; x++)
            {
                map[y, x] = CharToTile(line[x]);
            }
        }

        return map;
    }

    private static Tile CharToTile(char c) => c switch
    {
        '#' => Tile.Wall,
        '@' => Tile.Player,
        '$' => Tile.Box,
        '.' => Tile.Target,
        '*' => Tile.BoxOnTarget,
        ' ' => Tile.Empty,
        _ => Tile.Empty
    };
}