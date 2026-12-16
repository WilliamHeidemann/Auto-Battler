using System;
using System.Collections.Generic;
using Domain.Models.Enums;
using Presentation;
using Presentation.Containers;
using Presentation.Recipes;
using UnityEditor;
using UnityEngine;

internal sealed class WeaponBrowserWindow : EditorWindow
{
    private const string WeaponsFolder = "Assets/Game Content/Weapons";
    private const string DefaultContainerPath = "Assets/Game Content/Containers/Weapon Container.asset";

    [SerializeField] private WeaponContainer _container;
    [SerializeField] private WeaponRecipe _selected;
    private readonly List<WeaponRecipe> _weapons = new();
    private UnityEditor.Editor _recipeEditor;
    private Vector2 _listScroll;
    private Vector2 _detailsScroll;

    [MenuItem("Tools/Weapon Browser")]
    private static void Open()
    {
        GetWindow<WeaponBrowserWindow>("Weapon Browser");
    }

    private void OnEnable()
    {
        if (_container == null)
            _container = AssetDatabase.LoadAssetAtPath<WeaponContainer>(DefaultContainerPath);
        RefreshWeapons();
    }

    private void OnDisable()
    {
        if (_recipeEditor != null)
            DestroyImmediate(_recipeEditor);
    }

    private void OnProjectChange()
    {
        RefreshWeapons();
        Repaint();
    }

    private void RefreshWeapons()
    {
        _weapons.Clear();
        if (!AssetDatabase.IsValidFolder(WeaponsFolder))
            return;

        foreach (string guid in AssetDatabase.FindAssets("t:WeaponRecipe", new[] { WeaponsFolder }))
        {
            WeaponRecipe recipe = AssetDatabase.LoadAssetAtPath<WeaponRecipe>(AssetDatabase.GUIDToAssetPath(guid));
            if (recipe != null)
                _weapons.Add(recipe);
        }

        _weapons.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
    }

    private void OnGUI()
    {
        _container = (WeaponContainer)EditorGUILayout.ObjectField("Weapon Container", _container,
            typeof(WeaponContainer), false);
        if (_container == null)
            EditorGUILayout.HelpBox("Select the weapon container used by the game to duplicate weapons.", MessageType.Warning);
        if (!AssetDatabase.IsValidFolder(WeaponsFolder))
            EditorGUILayout.HelpBox("Weapon folder not found: " + WeaponsFolder, MessageType.Warning);

        using (new EditorGUILayout.HorizontalScope())
        {
            DrawWeaponList();
            DrawDetails();
        }
    }

    private void DrawWeaponList()
    {
        using (new EditorGUILayout.VerticalScope(GUILayout.Width(260)))
        {
            EditorGUILayout.LabelField("Weapons", EditorStyles.boldLabel);
            _listScroll = EditorGUILayout.BeginScrollView(_listScroll);
            foreach (WeaponRecipe weapon in _weapons)
            {
                if (weapon == null)
                    continue;

                Rect row = GUILayoutUtility.GetRect(0, 52, GUILayout.ExpandWidth(true));
                if (GUI.Button(row, GUIContent.none, weapon == _selected ? EditorStyles.helpBox : GUIStyle.none))
                {
                    _selected = weapon;
                    GUI.FocusControl(null);
                }

                Texture preview = weapon.Icon != null ? AssetPreview.GetAssetPreview(weapon.Icon) : null;
                if (preview == null && weapon.Icon != null)
                {
                    preview = AssetPreview.GetMiniThumbnail(weapon.Icon);
                    if (AssetPreview.IsLoadingAssetPreview(weapon.Icon.GetEntityId()))
                        Repaint();
                }
                if (preview != null)
                    GUI.DrawTexture(new Rect(row.x + 4, row.y + 4, 44, 44), preview, ScaleMode.ScaleToFit, true);

                var serializedWeapon = new SerializedObject(weapon);
                SerializedProperty rarity = serializedWeapon.FindProperty("_rarity");
                var nameStyle = new GUIStyle(EditorStyles.label);
                nameStyle.normal.textColor = RarityColor((Rarity)rarity.enumValueIndex);
                GUI.Label(new Rect(row.x + 54, row.y + 4, row.width - 58, 44), weapon.name, nameStyle);
            }
            EditorGUILayout.EndScrollView();
        }
    }

    private void DrawDetails()
    {
        using (new EditorGUILayout.VerticalScope())
        {
            if (_selected == null)
            {
                EditorGUILayout.HelpBox("Select a weapon to edit its recipe.", MessageType.Info);
                return;
            }

            if (_container != null &&
                (_container.WeaponRecipes == null || !_container.WeaponRecipes.Contains(_selected)))
                EditorGUILayout.HelpBox("This weapon is not in the selected container.", MessageType.Warning);

            using (new EditorGUI.DisabledScope(_container == null))
            {
                if (GUILayout.Button("Duplicate Weapon"))
                    DuplicateWeapon();
            }

            _detailsScroll = EditorGUILayout.BeginScrollView(_detailsScroll);
            UnityEditor.Editor.CreateCachedEditor(_selected, null, ref _recipeEditor);
            _recipeEditor.OnInspectorGUI();
            EditorGUILayout.EndScrollView();
        }
    }

    private void DuplicateWeapon()
    {
        var serializedContainer = new SerializedObject(_container);
        SerializedProperty recipes = serializedContainer.FindProperty("_weaponRecipes");
        if (recipes == null || !recipes.isArray)
        {
            EditorUtility.DisplayDialog("Cannot duplicate weapon", "The selected container has no weapon recipe list.", "OK");
            return;
        }

        string sourcePath = AssetDatabase.GetAssetPath(_selected);
        int separator = sourcePath.LastIndexOf('/');
        if (separator < 0)
        {
            EditorUtility.DisplayDialog("Cannot duplicate weapon", "The selected weapon is not an asset.", "OK");
            return;
        }

        string path = AssetDatabase.GenerateUniqueAssetPath(
            sourcePath.Substring(0, separator + 1) + _selected.name + " Copy.asset");
        AssetDatabase.SaveAssetIfDirty(_selected);
        if (!AssetDatabase.CopyAsset(sourcePath, path))
        {
            EditorUtility.DisplayDialog("Cannot duplicate weapon", "Could not copy the weapon asset to " + path, "OK");
            return;
        }

        WeaponRecipe copy = AssetDatabase.LoadAssetAtPath<WeaponRecipe>(path);
        if (copy == null)
        {
            EditorUtility.DisplayDialog("Cannot register weapon",
                "The copied asset could not be loaded at " + path + ". Check the asset before retrying.", "OK");
            return;
        }

        serializedContainer.Update();
        int index = recipes.arraySize;
        recipes.InsertArrayElementAtIndex(index);
        recipes.GetArrayElementAtIndex(index).objectReferenceValue = copy;
        serializedContainer.ApplyModifiedProperties();
        AssetDatabase.SaveAssetIfDirty(_container);
        _selected = copy;
        RefreshWeapons();
    }

    private static Color RarityColor(Rarity rarity)
    {
        return rarity switch
        {
            Rarity.Common => Color.white,
            Rarity.Uncommon => Color.green,
            Rarity.Rare => new Color(0.25f, 0.55f, 1f),
            Rarity.Epic => new Color(0.75f, 0.35f, 1f),
            Rarity.Legendary => new Color(1f, 0.6f, 0f),
            _ => Color.white
        };
    }
}
