using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Fara.FaraMultiAvatarExporter.Editor
{
    [ExcludeFromCodeCoverage]
    public sealed class MultiAvatarExporterWindow : EditorWindow
    {
        private readonly MultiAvatarExportProcessor _processor = new();
        private readonly List<GameObject> _avatarPrefabs = new();
        private Vector2 _scroll;
        private int _lastFocusedIndex = -1;

        private enum Language
        {
            Japanese,
            English
        }

        [MenuItem("FaraScripts/MultiAvatarExporter")]
        public static void ShowWindow()
        {
            var window = GetWindow<MultiAvatarExporterWindow>(L10N.Exporter.WindowTitle);
            window.minSize = new Vector2(400, 500);
        }

        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            EditorGUILayout.Space(6);
            DrawLanguageBlock();

            EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

            GUILayout.Label(L10N.Exporter.AvatarSettings, EditorStyles.boldLabel);
            DrawAvatarListBlock();

            EditorGUILayout.Space(10);
            GUILayout.Label(L10N.Exporter.ExportSettings, EditorStyles.boldLabel);

            // lilToon出力先
            var lilDir = _processor.ExportDirectoryLilToon;
            DrawPathField(L10N.Exporter.LiltoonExportPath, ref lilDir);
            _processor.ExportDirectoryLilToon = lilDir;
            
            // MToon出力先
            var mToonDir = _processor.ExportDirectoryMToon;
            DrawPathField(L10N.Exporter.MToonExportPath, ref mToonDir);
            _processor.ExportDirectoryMToon = mToonDir;
            
            EditorGUILayout.Space(20);
            using (new EditorGUI.DisabledScope(_avatarPrefabs.Count(a => a is not null) == 0))
            {
                if (GUILayout.Button(L10N.Exporter.ExecuteButton, GUILayout.Height(40)))
                {
                    ExecuteProcess();
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawLanguageBlock()
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(L10N.Exporter.Language, GUILayout.Width(140));

            var current = IsJapanese ? Language.Japanese : Language.English;
            var next = (Language) EditorGUILayout.EnumPopup(current, GUILayout.ExpandWidth(true));

            if (next == Language.Japanese != IsJapanese)
            {
                LocalizationManager.IsJapanese = next == Language.Japanese;
                Repaint();
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawAvatarListBlock()
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PrefixLabel(L10N.Exporter.AvatarCount);

            var newSize = EditorGUILayout.IntField(_avatarPrefabs.Count, GUILayout.ExpandWidth(true));
            if (newSize != _avatarPrefabs.Count)
            {
                newSize = Mathf.Max(0, newSize);
                while (newSize > _avatarPrefabs.Count) _avatarPrefabs.Add(null);
                while (newSize < _avatarPrefabs.Count) _avatarPrefabs.RemoveAt(_avatarPrefabs.Count - 1);
            }

            if (GUILayout.Button("+", GUILayout.Width(25)))
            {
                _avatarPrefabs.Add(null);
                GUI.FocusControl(null);
            }

            if (GUILayout.Button("-", GUILayout.Width(25)))
            {
                if (_lastFocusedIndex >= 0 && _lastFocusedIndex < _avatarPrefabs.Count)
                {
                    _avatarPrefabs.RemoveAt(_lastFocusedIndex);
                    _lastFocusedIndex = -1;
                }
                else if (_avatarPrefabs.Count > 0)
                {
                    _avatarPrefabs.RemoveAt(_avatarPrefabs.Count - 1);
                }

                GUI.FocusControl(null);
            }

            EditorGUILayout.EndHorizontal();

            for (var i = 0; i < _avatarPrefabs.Count; i++)
            {
                var rect = EditorGUILayout.GetControlRect();
                if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
                {
                    _lastFocusedIndex = i;
                }

                _avatarPrefabs[i] = (GameObject)EditorGUI.ObjectField(rect, L10N.Exporter.AvatarLabel(i + 1), _avatarPrefabs[i], typeof(GameObject), true);
            }

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PrefixLabel(L10N.Exporter.AvatarLabel(_avatarPrefabs.Count + 1));

            EditorGUI.BeginChangeCheck();
            var picked = (GameObject)EditorGUILayout.ObjectField(GUIContent.none, null, typeof(GameObject), true);
            if (EditorGUI.EndChangeCheck() && picked is not null)
            {
                if (!_avatarPrefabs.Contains(picked))
                {
                    _avatarPrefabs.Add(picked);
                }

                GUI.FocusControl(null);
            }

            EditorGUILayout.EndHorizontal();

            var dropRect = GUILayoutUtility.GetLastRect();
            HandleDragAndDrop(dropRect);
        }

        private static void DrawPathField(string label, ref string pathValue)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                pathValue = EditorGUILayout.TextField(label, pathValue);
                if (!GUILayout.Button("...", GUILayout.Width(30))) return;
            
                var path = EditorUtility.OpenFolderPanel("Select Export Folder", pathValue, "");
                if (!string.IsNullOrEmpty(path))
                {
                    pathValue = path;
                }
            }
        }

        private static bool IsJapanese => LocalizationManager.IsJapanese;

        private void HandleDragAndDrop(Rect dropRect)
        {
            var e = Event.current;
            if (!dropRect.Contains(e.mousePosition)) return;

            switch (e.type)
            {
                case EventType.DragUpdated:
                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                    e.Use();
                    break;
                case EventType.DragPerform:
                {
                    DragAndDrop.AcceptDrag();
                    foreach (var obj in DragAndDrop.objectReferences)
                    {
                        if (obj is GameObject go && !_avatarPrefabs.Contains(go))
                        {
                            _avatarPrefabs.Add(go);
                        }
                    }

                    e.Use();
                    break;
                }
            }
        }

        private void ExecuteProcess()
        {
            try
            {
                _processor.Execute(_avatarPrefabs);
                EditorUtility.DisplayDialog(L10N.Complete, L10N.ProcessFinished, "OK");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Batch process error: {ex.Message}\n{ex.StackTrace}");
            }
        }
    }
}