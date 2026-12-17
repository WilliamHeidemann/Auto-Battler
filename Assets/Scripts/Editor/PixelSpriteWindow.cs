using System;
using System.Collections.Generic;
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
    private readonly List<BatchSource> _batchSources = new List<BatchSource>();
    private Vector2 _windowScroll;
    private Vector2 _batchScroll;

    private sealed class BatchSource
    {
        public Sprite Sprite;
        public string Path;
        public string Name;
    }

    [MenuItem("Tools/Pixel Sprite Converter")]
    private static void Open()
    {
        GetWindow<PixelSpriteWindow>("Pixel Sprite Converter");
    }

    private void OnGUI()
    {
        _windowScroll = EditorGUILayout.BeginScrollView(_windowScroll);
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

        DrawBatchControls();
        EditorGUILayout.EndScrollView();
    }

    private void DrawBatchControls()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Batch conversion", EditorStyles.boldLabel);
        Rect dropArea = GUILayoutUtility.GetRect(0, 55, GUILayout.ExpandWidth(true));
        GUI.Box(dropArea, "Drag sprites or PNG/JPEG files here");
        Event current = Event.current;
        if (dropArea.Contains(current.mousePosition) &&
            (current.type == EventType.DragUpdated || current.type == EventType.DragPerform))
        {
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            if (current.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                AddDroppedSources();
            }
            current.Use();
        }

        EditorGUILayout.LabelField("Queued: " + _batchSources.Count);
        if (_batchSources.Count > 0)
        {
            _batchScroll = EditorGUILayout.BeginScrollView(_batchScroll, GUILayout.Height(100));
            for (int i = 0; i < _batchSources.Count; i++)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(_batchSources[i].Name);
                    if (GUILayout.Button("Remove", GUILayout.Width(70)))
                    {
                        _batchSources.RemoveAt(i);
                        break;
                    }
                }
            }
            EditorGUILayout.EndScrollView();
            if (GUILayout.Button("Clear queue"))
                _batchSources.Clear();
        }

        using (new EditorGUI.DisabledScope(_batchSources.Count == 0))
        {
            if (GUILayout.Button("Convert all and choose folder"))
                ConvertBatch();
        }
    }

    private void AddDroppedSources()
    {
        HashSet<string> handledPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int unsupported = 0;
        foreach (UnityEngine.Object item in DragAndDrop.objectReferences)
        {
            Sprite sprite = item as Sprite;
            string path = AssetDatabase.GetAssetPath(item);
            if (sprite != null)
            {
                AddSprite(sprite);
                handledPaths.Add(path);
            }
            else if (item is Texture2D && IsSupportedImage(path))
            {
                bool foundSprite = false;
                foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (asset is Sprite child)
                    {
                        AddSprite(child);
                        foundSprite = true;
                    }
                }
                if (!foundSprite)
                    AddFile(path);
                handledPaths.Add(path);
            }
        }

        foreach (string path in DragAndDrop.paths)
        {
            if (handledPaths.Contains(path))
                continue;
            if (IsSupportedImage(path) && File.Exists(path))
                AddFile(path);
            else
                unsupported++;
        }

        if (unsupported > 0)
            EditorUtility.DisplayDialog("Unsupported items",
                unsupported + " item(s) were not added. Drop sprites or PNG/JPEG files.", "OK");
    }

    private static bool IsSupportedImage(string path)
    {
        string extension = Path.GetExtension(path);
        return extension.Equals(".png", StringComparison.OrdinalIgnoreCase) ||
               extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
               extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase);
    }

    private void AddSprite(Sprite sprite)
    {
        if (!_batchSources.Exists(source => source.Sprite == sprite))
            _batchSources.Add(new BatchSource { Sprite = sprite, Name = sprite.name });
    }

    private void AddFile(string path)
    {
        string fullPath = Path.GetFullPath(path);
        if (!_batchSources.Exists(source => source.Sprite == null &&
            string.Equals(source.Path, fullPath, StringComparison.OrdinalIgnoreCase)))
            _batchSources.Add(new BatchSource { Path = fullPath, Name = Path.GetFileNameWithoutExtension(fullPath) });
    }

    private void SelectSource()
    {
        string path = EditorUtility.OpenFilePanel("Select an image", "", "");
        if (string.IsNullOrEmpty(path))
            return;

        if (!IsSupportedImage(path))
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
            source = LoadImage(_sourcePath);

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
            Sprite sprite = SaveTexture(_preview, path, ref created);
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

    private void ConvertBatch()
    {
        if (float.IsNaN(_pixelsPerUnit) || float.IsInfinity(_pixelsPerUnit) || _pixelsPerUnit <= 0)
        {
            EditorUtility.DisplayDialog("Invalid pixels per unit", "Enter a finite value greater than zero.", "OK");
            return;
        }

        string folder = EditorUtility.OpenFolderPanel("Choose sprite output folder", Application.dataPath, "");
        if (string.IsNullOrEmpty(folder))
            return;
        string assetFolder = FileUtil.GetProjectRelativePath(folder);
        if (string.IsNullOrEmpty(assetFolder) || !AssetDatabase.IsValidFolder(assetFolder) ||
            !(assetFolder == "Assets" || assetFolder.StartsWith("Assets/", StringComparison.Ordinal)))
        {
            EditorUtility.DisplayDialog("Invalid folder", "Choose a folder inside this project's Assets folder.", "OK");
            return;
        }

        int succeeded = 0;
        bool cancelled = false;
        List<string> failures = new List<string>();
        try
        {
            for (int i = 0; i < _batchSources.Count; i++)
            {
                BatchSource item = _batchSources[i];
                if (EditorUtility.DisplayCancelableProgressBar("Converting sprites", item.Name,
                        (float)i / _batchSources.Count))
                {
                    cancelled = true;
                    break;
                }

                Texture2D source = null;
                Texture2D converted = null;
                bool created = false;
                string path = null;
                try
                {
                    if (item.Sprite != null)
                        source = LoadSprite(item.Sprite);
                    else if (!string.IsNullOrEmpty(item.Path))
                        source = LoadImage(item.Path);
                    else
                        throw new InvalidDataException("The source sprite no longer exists.");
                    converted = PixelSpriteConverter.Convert(
                        source, GridSizes[_gridIndex], _limitPalette ? _paletteSize : 0);
                    string name = item.Name;
                    foreach (char invalid in Path.GetInvalidFileNameChars())
                        name = name.Replace(invalid, '_');
                    path = AssetDatabase.GenerateUniqueAssetPath(assetFolder + "/" + name + "-pixel.png");
                    SaveTexture(converted, path, ref created);
                    succeeded++;
                }
                catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException ||
                                                  exception is ArgumentException || exception is UnityException)
                {
                    string message = item.Name + ": " + exception.Message;
                    if (created)
                        message += " A PNG may have been created at " + path + ".";
                    failures.Add(message);
                    Debug.LogError("Pixel sprite conversion failed: " + message);
                }
                finally
                {
                    if (source != null)
                        DestroyImmediate(source);
                    if (converted != null)
                        DestroyImmediate(converted);
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        string summary = (cancelled ? "Cancelled. " : "") + "Converted " + succeeded + " sprite(s).";
        if (failures.Count > 0)
            summary += "\n" + failures.Count + " failed; see the Console for details.\n" +
                       string.Join("\n", failures.GetRange(0, Math.Min(5, failures.Count)));
        EditorUtility.DisplayDialog("Batch conversion", summary, "OK");
    }

    private static Texture2D LoadImage(string path)
    {
        byte[] data = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        bool loaded = false;
        try
        {
            if (!ImageConversion.LoadImage(texture, data, false))
                throw new InvalidDataException("Unity could not decode the image.");
            loaded = true;
            return texture;
        }
        finally
        {
            if (!loaded)
                DestroyImmediate(texture);
        }
    }

    private static Texture2D LoadSprite(Sprite sprite)
    {
        if (sprite.packed)
            throw new InvalidDataException("Packed sprites cannot be converted; use the original sprite asset.");

        Texture2D texture = sprite.texture;
        Rect rect = sprite.textureRect;
        RenderTexture temporary = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGB32);
        RenderTexture previous = RenderTexture.active;
        Texture2D result = null;
        try
        {
            Graphics.Blit(texture, temporary);
            RenderTexture.active = temporary;
            result = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false);
            result.ReadPixels(rect, 0, 0);
            result.Apply();
            return result;
        }
        catch
        {
            if (result != null)
                DestroyImmediate(result);
            throw;
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(temporary);
        }
    }

    private Sprite SaveTexture(Texture2D texture, string path, ref bool created)
    {
        byte[] png = texture.EncodeToPNG();
        if (png == null || png.Length == 0)
            throw new InvalidDataException("Unity could not encode the image as a PNG.");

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
        return sprite;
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
