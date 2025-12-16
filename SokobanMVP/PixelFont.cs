using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

public static class PixelFont
{
    private static readonly Dictionary<char, string[]> _glyphs = new()
    {
        [' '] = new[] { "     ", "     ", "     ", "     ", "     " },
        ['A'] = new[] { " ███ ", "█   █", "█████", "█   █", "█   █" },
        ['B'] = new[] { "████ ", "█   █", "████ ", "█   █", "████ " },
        ['C'] = new[] { " ███ ", "█   █", "█    ", "█   █", " ███ " },
        ['D'] = new[] { "████ ", "█   █", "█   █", "█   █", "████ " },
        ['E'] = new[] { "█████", "█    ", "█████", "█    ", "█████" },
        ['F'] = new[] { "█████", "█    ", "█████", "█    ", "█    " },
        ['G'] = new[] { " ███ ", "█   █", "█  ██", "█   █", " ███ " },
        ['H'] = new[] { "█   █", "█   █", "█████", "█   █", "█   █" },
        ['I'] = new[] { "█████", "  █  ", "  █  ", "  █  ", "█████" },
        ['J'] = new[] { "    █", "    █", "    █", "█   █", " ███ " },
        ['K'] = new[] { "█  ██", "█ █  ", "██   ", "█ █  ", "█  ██" },
        ['L'] = new[] { "█    ", "█    ", "█    ", "█    ", "█████" },
        ['M'] = new[] { "█   █", "██ ██", "█ █ █", "█   █", "█   █" },
        ['N'] = new[] { "█  ██", "█ █ █", "█  ██", "█   █", "█   █" },
        ['O'] = new[] { " ███ ", "█   █", "█   █", "█   █", " ███ " },
        ['P'] = new[] { "████ ", "█   █", "████ ", "█    ", "█    " },
        ['Q'] = new[] { " ███ ", "█   █", "█ █ █", "█  ██", " ████" },
        ['R'] = new[] { "████ ", "█   █", "████ ", "█  █ ", "█   ██" },
        ['S'] = new[] { " ███ ", "█    ", " ███ ", "    █", " ███ " },
        ['T'] = new[] { "█████", "  █  ", "  █  ", "  █  ", "  █  " },
        ['U'] = new[] { "█   █", "█   █", "█   █", "█   █", " ███ " },
        ['V'] = new[] { "█   █", "█   █", "█   █", " █ █ ", "  █  " },
        ['W'] = new[] { "█   █", "█   █", "█ █ █", "██ ██", "█   █" },
        ['X'] = new[] { "█   █", " █ █ ", "  █  ", " █ █ ", "█   █" },
        ['Y'] = new[] { "█   █", " █ █ ", "  █  ", "  █  ", "  █  " },
        ['Z'] = new[] { "█████", "   █ ", "  █  ", " █   ", "█████" },
        ['0'] = new[] { " ███ ", "█   █", "█   █", "█   █", " ███ " },
        ['1'] = new[] { "  █  ", " ██  ", "  █  ", "  █  ", " ███ " },
        ['2'] = new[] { " ███ ", "    █", " ███ ", "█    ", " ███ " },
        ['3'] = new[] { " ███ ", "    █", " ███ ", "    █", " ███ " },
        ['4'] = new[] { "█   █", "█   █", "█████", "    █", "    █" },
        ['5'] = new[] { "█████", "█    ", " ███ ", "    █", " ███ " },
        ['6'] = new[] { " ███ ", "█    ", "█████", "█   █", " ███ " },
        ['7'] = new[] { "█████", "    █", "   █ ", "  █  ", " █   " },
        ['8'] = new[] { " ███ ", "█   █", " ███ ", "█   █", " ███ " },
        ['9'] = new[] { " ███ ", "█   █", " ████", "    █", " ███ " },
        ['.'] = new[] { "     ", "     ", "     ", "     ", "  █  " },
        ['!'] = new[] { "  █  ", "  █  ", "  █  ", "     ", "  █  " },
        ['?'] = new[] { " ███ ", "    █", "  ██ ", "     ", "  █  " },
        ['-'] = new[] { "     ", "     ", "█████", "     ", "     " },
        [':'] = new[] { "     ", "  █  ", "     ", "  █  ", "     " },
        [','] = new[] { "     ", "     ", "     ", "  █  ", " █   " },
        ['\''] = new[] { "  █  ", "  █  ", "     ", "     ", "     " },
        ['/'] = new[] { "    █", "   █ ", "  █  ", " █   ", "█    " },
        ['\\'] = new[] { "█    ", " █   ", "  █  ", "   █ ", "    █" },
        ['('] = new[] { "  █  ", " █   ", " █   ", " █   ", "  █  " },
        [')'] = new[] { "  █  ", "   █ ", "   █ ", "   █ ", "  █  " },
    };

    public static void DrawText(SpriteBatch spriteBatch, GraphicsDevice device, string text, Vector2 position, Color color, int scale = 2)
    {
        if (string.IsNullOrEmpty(text)) return;

        Texture2D pixel = CreatePixelTexture(device, color);
        int x = (int)position.X;
        int y = (int)position.Y;

        foreach (char c in text)
        {
            DrawChar(spriteBatch, pixel, c, x, y, scale);
            x += 6 * scale; 
        }
    }

    private static void DrawChar(SpriteBatch spriteBatch, Texture2D pixel, char c, int x, int y, int scale)
    {
        char key = char.ToUpper(c);
        if (!_glyphs.TryGetValue(key, out string[] glyph)) return;

        for (int row = 0; row < glyph.Length; row++)
        {
            string line = glyph[row];
            for (int col = 0; col < line.Length; col++)
            {
                if (line[col] == '█')
                {
                    var rect = new Rectangle(x + col * scale, y + row * scale, scale, scale);
                    spriteBatch.Draw(pixel, rect, Color.White);
                }
            }
        }
    }

    private static Texture2D CreatePixelTexture(GraphicsDevice device, Color color)
    {
        var texture = new Texture2D(device, 1, 1);
        texture.SetData(new[] { color });
        return texture;
    }
}