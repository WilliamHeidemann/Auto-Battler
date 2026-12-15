using System;
using System.Collections.Generic;
using UnityEngine;

internal static class PixelSpriteConverter
{
    private const int OutputSize = 128;

    public static Texture2D Convert(Texture2D source, int gridSize, int paletteSize)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));
        if (gridSize <= 0 || OutputSize % gridSize != 0)
            throw new ArgumentOutOfRangeException(nameof(gridSize));
        if (paletteSize < 0 || paletteSize == 1 || paletteSize > 64)
            throw new ArgumentOutOfRangeException(nameof(paletteSize));

        Color32[] sourcePixels = source.GetPixels32();
        int width = source.width;
        int height = source.height;
        double scale = (double)gridSize / Math.Max(width, height);
        double offsetX = (gridSize - width * scale) / 2;
        double offsetY = (gridSize - height * scale) / 2;
        Color32[] grid = new Color32[gridSize * gridSize];

        for (int y = 0; y < gridSize; y++)
        {
            double sourceBottom = Math.Max(0, (y - offsetY) / scale);
            double sourceTop = Math.Min(height, (y + 1 - offsetY) / scale);
            if (sourceBottom >= sourceTop)
                continue;

            for (int x = 0; x < gridSize; x++)
            {
                double sourceLeft = Math.Max(0, (x - offsetX) / scale);
                double sourceRight = Math.Min(width, (x + 1 - offsetX) / scale);
                if (sourceLeft >= sourceRight)
                    continue;

                double alpha = 0;
                double red = 0;
                double green = 0;
                double blue = 0;
                for (int sy = (int)Math.Floor(sourceBottom); sy < Math.Ceiling(sourceTop); sy++)
                {
                    double overlapY = Math.Min(sy + 1, sourceTop) - Math.Max(sy, sourceBottom);
                    for (int sx = (int)Math.Floor(sourceLeft); sx < Math.Ceiling(sourceRight); sx++)
                    {
                        double overlapX = Math.Min(sx + 1, sourceRight) - Math.Max(sx, sourceLeft);
                        Color32 pixel = sourcePixels[sy * width + sx];
                        double weight = overlapX * overlapY * pixel.a / 255.0;
                        alpha += weight;
                        red += pixel.r * weight;
                        green += pixel.g * weight;
                        blue += pixel.b * weight;
                    }
                }

                if (alpha > 0)
                {
                    grid[y * gridSize + x] = new Color32(
                        ToByte(red / alpha), ToByte(green / alpha), ToByte(blue / alpha),
                        ToByte(alpha * scale * scale * 255));
                }
            }
        }

        if (paletteSize > 0)
            ReducePalette(grid, paletteSize);

        int blockSize = OutputSize / gridSize;
        Color32[] output = new Color32[OutputSize * OutputSize];
        for (int y = 0; y < OutputSize; y++)
        {
            for (int x = 0; x < OutputSize; x++)
                output[y * OutputSize + x] = grid[y / blockSize * gridSize + x / blockSize];
        }

        Texture2D result = new Texture2D(OutputSize, OutputSize, TextureFormat.RGBA32, false);
        result.filterMode = FilterMode.Point;
        result.wrapMode = TextureWrapMode.Clamp;
        result.SetPixels32(output);
        result.Apply();
        return result;
    }

    private static void ReducePalette(Color32[] pixels, int paletteSize)
    {
        List<Color32> visible = new List<Color32>();
        foreach (Color32 pixel in pixels)
        {
            if (pixel.a != 0)
                visible.Add(pixel);
        }

        if (visible.Count == 0)
            return;

        List<List<Color32>> boxes = new List<List<Color32>> { visible };
        while (boxes.Count < paletteSize)
        {
            int bestBox = -1;
            int bestChannel = 0;
            int bestScore = 0;
            for (int i = 0; i < boxes.Count; i++)
            {
                List<Color32> box = boxes[i];
                if (box.Count < 2)
                    continue;

                int[] min = { 255, 255, 255 };
                int[] max = { 0, 0, 0 };
                foreach (Color32 color in box)
                {
                    for (int channel = 0; channel < 3; channel++)
                    {
                        int value = Channel(color, channel);
                        min[channel] = Math.Min(min[channel], value);
                        max[channel] = Math.Max(max[channel], value);
                    }
                }

                for (int channel = 0; channel < 3; channel++)
                {
                    int score = (max[channel] - min[channel]) * box.Count;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestBox = i;
                        bestChannel = channel;
                    }
                }
            }

            if (bestBox < 0)
                break;

            List<Color32> selected = boxes[bestBox];
            int sortChannel = bestChannel;
            selected.Sort((a, b) =>
            {
                int comparison = Channel(a, sortChannel).CompareTo(Channel(b, sortChannel));
                if (comparison != 0) return comparison;
                comparison = a.r.CompareTo(b.r);
                if (comparison != 0) return comparison;
                comparison = a.g.CompareTo(b.g);
                return comparison != 0 ? comparison : a.b.CompareTo(b.b);
            });
            int midpoint = selected.Count / 2;
            boxes.Add(selected.GetRange(midpoint, selected.Count - midpoint));
            selected.RemoveRange(midpoint, selected.Count - midpoint);
        }

        List<Color32> palette = new List<Color32>(boxes.Count);
        foreach (List<Color32> box in boxes)
        {
            double red = 0;
            double green = 0;
            double blue = 0;
            double weight = 0;
            foreach (Color32 color in box)
            {
                red += color.r * color.a;
                green += color.g * color.a;
                blue += color.b * color.a;
                weight += color.a;
            }

            palette.Add(new Color32(ToByte(red / weight), ToByte(green / weight), ToByte(blue / weight), 255));
        }

        for (int i = 0; i < pixels.Length; i++)
        {
            Color32 pixel = pixels[i];
            if (pixel.a == 0)
                continue;

            int bestDistance = int.MaxValue;
            Color32 closest = palette[0];
            foreach (Color32 color in palette)
            {
                int dr = pixel.r - color.r;
                int dg = pixel.g - color.g;
                int db = pixel.b - color.b;
                int distance = dr * dr + dg * dg + db * db;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    closest = color;
                }
            }

            pixels[i] = new Color32(closest.r, closest.g, closest.b, pixel.a);
        }
    }

    private static int Channel(Color32 color, int channel)
    {
        return channel == 0 ? color.r : channel == 1 ? color.g : color.b;
    }

    private static byte ToByte(double value)
    {
        return (byte)Math.Max(0, Math.Min(255, Math.Round(value)));
    }
}
