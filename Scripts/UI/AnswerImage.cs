using Godot;
using System;

public static class AnswerImage
{
    public static Texture Load(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        try
        {
            int separator = value.IndexOf(',');
            byte[] bytes = Convert.FromBase64String(separator >= 0 ? value.Substring(separator + 1) : value);
            using (Image image = new Image())
            {
                if (image.LoadPngFromBuffer(bytes) != Error.Ok) return null;
                ImageTexture texture = new ImageTexture();
                texture.CreateFromImage(image);
                return texture;
            }
        }
        catch (FormatException) { return null; }
    }
}
