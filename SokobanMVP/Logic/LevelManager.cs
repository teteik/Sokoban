using System;
using System.Collections.Generic;
using System.IO;

public class LevelManager
{
    private readonly string levelsDirectory;
    private readonly List<string> levelFiles;
    private int currentLevelIndex = 0;
    public int CurrentLevelNumber => currentLevelIndex + 1;
    public int TotalLevels => levelFiles.Count;

    public LevelManager(string levelsDirectory)
    {
        this.levelsDirectory = levelsDirectory;
        if (!Directory.Exists(levelsDirectory))
            throw new DirectoryNotFoundException($"Levels directory not found: {levelsDirectory}");

        levelFiles = new List<string>(Directory.GetFiles(levelsDirectory, "level*.txt"));
        levelFiles.Sort(); 
    }

    public Tile[,] GetCurrentLevel()
    {
        if (levelFiles.Count == 0)
            throw new InvalidOperationException("No levels found.");

        return LevelLoader.LoadLevel(levelFiles[currentLevelIndex]);
    }

    public bool TryLoadNextLevel()
    {
        if (currentLevelIndex + 1 < levelFiles.Count)
        {
            currentLevelIndex++;
            return true;
        }
        return false;
    }

    public bool TryLoadPreviousLevel()
    {
        if (currentLevelIndex > 0)
        {
            currentLevelIndex--;
            return true;
        }
        return false;
    }

    public void SelectLevel(int index)
    {
        if (index < 0 || index >= levelFiles.Count)
            throw new ArgumentOutOfRangeException(nameof(index));
        currentLevelIndex = index;
    }
}