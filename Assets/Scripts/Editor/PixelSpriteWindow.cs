using System;
using System.IO;
using UnityEditor;
using UnityEngine;

internal sealed class PixelSpriteWindow : EditorWindow
{
    private static readonly string[] GridLabels = { "16 × 16", "32 × 32", "64 × 64", "128 × 128" };
    private static readonly int[] GridSizes = { 16, 32, 64, 128 };

    private string _sourcePath;
    private int _gridIndex = 3;
    private bool _limitPalette;
    private int _paletteSize = 16;
    private float _pixelsPerUnit = 60;
    private Texture2D _preview;
    private Texture2D _checkerboard;
    private bool _previewOutOfDate;

    [MenuItem("Tools/Pixel Sprite Converter")]
    private static void Open()
    {
        GetWindow<PixelSpriteWindow>("Pixel Sprite Converter");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Source image", EditorStyles.boldLabel);
        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.SelectableLabel(
                string.IsNullOrEmpty(_sourcePath) ? "Select a PNG or JPEG" : _sourcePath,
                EditorStyles.textField, GUILayout.Height(EditorGUIUtility.singleLineHeight));
            if (GUILayout.Button("Browse", GUILayout.Width(80)))
                SelectSource();
        }

        EditorGUI.BeginChangeCheck();
        _gridIndex = EditorGUILayout.Popup("Pixel grid", _gridIndex, GridLabels);
        _limitPalette = EditorGUILayout.Toggle("Limit colors", _limitPalette);
        if (_limitPalette)
            _paletteSize = EditorGUILayout.IntSlider("Maximum colors", _paletteSize, 2, 64);
        if (EditorGUI.EndChangeCheck())
            _previewOutOfDate = true;

        _pixelsPerUnit = EditorGUILayout.FloatField("Pixels per unit", _pixelsPerUnit);
        EditorGUILayout.HelpBox(
            "The image is fitted on a transparent 128 × 128 canvas. Opaque backgrounds are retained.",
            MessageType.Info);

        using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(_sourcePath)))
        {
            if (GUILayout.Button("Generate preview"))
                GeneratePreview();
        }

        if (_preview != null)
        {
            if (_previewOutOfDate)
                EditorGUILayout.HelpBox("Settings changed. Generate the preview again before saving.", MessageType.Warning);
            Rect rect = GUILayoutUtility.GetRect(256, 256, GUILayout.ExpandWidth(false));
            EnsureCheckerboard();
            GUI.DrawTextureWithTexCoords(rect, _checkerboard, new Rect(0, 0, 16, 16));
            GUI.DrawTexture(rect, _preview, ScaleMode.StretchToFill, true);
        }

        using (new EditorGUI.DisabledScope(_preview == null || _previewOutOfDate))
        {
            if (GUILayout.Button("Save sprite"))
                SaveSprite();
        }
    }

    private void SelectSource()
    {
        string path = EditorUtility.OpenFilePanel("Select an image", "", "");
        if (string.IsNullOrEmpty(path))
            return;

        string extension = Path.GetExtension(path);
        if (!extension.Equals(".png", StringComparison.OrdinalIgnoreCase) &&
            !extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) &&
            !extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase))
        {
            EditorUtility.DisplayDialog("Unsupported image", "Choose a PNG or JPEG file.", "OK");
            return;
        }

        _sourcePath = path;
        _previewOutOfDate = true;
    }

    private void GeneratePreview()
    {
        Texture2D source = null;
        try
        {
            byte[] data = File.ReadAllBytes(_sourcePath);
            source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!ImageConversion.LoadImage(source, data, false))
                throw new InvalidDataException("Unity could not decode the image.");

            Texture2D converted = PixelSpriteConverter.Convert(
                source, GridSizes[_gridIndex], _limitPalette ? _paletteSize : 0);
            if (_preview != null)
                DestroyImmediate(_preview);
            _preview = converted;
            _previewOutOfDate = false;
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException ||
                                          exception is ArgumentException || exception is UnityException)
        {
            _previewOutOfDate = true;
            EditorUtility.DisplayDialog("Image conversion failed", exception.Message, "OK");
        }
        finally
        {
            if (source != null)
                DestroyImmediate(source);
        }
    }

    private void SaveSprite()
    {
        if (float.IsNaN(_pixelsPerUnit) || float.IsInfinity(_pixelsPerUnit) || _pixelsPerUnit <= 0)
        {
            EditorUtility.DisplayDialog("Invalid pixels per unit", "Enter a finite value greater than zero.", "OK");
            return;
        }

        string path = EditorUtility.SaveFilePanelInProject(
            "Save pixel sprite", Path.GetFileNameWithoutExtension(_sourcePath) + "-pixel", "png",
            "Choose a new PNG asset.");
        if (string.IsNullOrEmpty(path))
            return;

        bool created = false;
        try
        {
            byte[] png = _preview.EncodeToPNG();
            if (png == null || png.Length == 0)
                throw new InvalidDataException("Unity could not encode the preview as a PNG.");

            using (FileStream stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
            {
                created = true;
                stream.Write(png, 0, png.Length);
            }

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
                throw new InvalidDataException("Unity could not import the PNG as a texture.");

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = _pixelsPerUnit;
            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            importer.SetTextureSettings(settings);
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();

            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
                throw new InvalidDataException("The PNG was imported, but Unity did not create a sprite.");
            Selection.activeObject = sprite;
            EditorGUIUtility.PingObject(sprite);
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException ||
                                          exception is ArgumentException || exception is UnityException)
        {
            string message = exception.Message;
            if (created)
                message += "\nA PNG may have been created at " + path + "; inspect it before trying again.";
            EditorUtility.DisplayDialog("Saving sprite failed", message, "OK");
        }
    }

    private void EnsureCheckerboard()
    {
        if (_checkerboard != null)
            return;

        _checkerboard = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        _checkerboard.filterMode = FilterMode.Point;
        _checkerboard.wrapMode = TextureWrapMode.Repeat;
        Color32 light = new Color32(190, 190, 190, 255);
        Color32 dark = new Color32(120, 120, 120, 255);
        _checkerboard.SetPixels32(new[] { light, dark, dark, light });
        _checkerboard.Apply();
    }

    private void OnDisable()
    {
        if (_preview != null)
            DestroyImmediate(_preview);
        if (_checkerboard != null)
            DestroyImmediate(_checkerboard);
    }
}
