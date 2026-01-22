using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Fara.FaraAvatarMultiExporter.Editor
{
    [ExcludeFromCodeCoverage]
    public sealed class AvatarMultiExporterWindow : EditorWindow
    {
        private readonly AvatarMultiExportProcessor _processor = new();
        private readonly List<GameObject> _avatarPrefabs = new();
        private Vector2 _scroll;
        private int _lastFocusedIndex = -1;

        private enum Language
        {
            Japanese,
            English
        }
        private static bool IsJapanese => LocalizationManager.IsJapanese;

        [MenuItem("FaraScripts/AvatarMultiExporter")]
        public static void ShowWindow()
        {
            var window = GetWindow<AvatarMultiExporterWindow>(L10N.Exporter.WindowTitle);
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
                RemoveLastOrSelected();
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

                _avatarPrefabs[i] = (GameObject) EditorGUI.ObjectField(rect, L10N.Exporter.AvatarLabel(i + 1),
                    _avatarPrefabs[i], typeof(GameObject), true);
            }

            // 追加用の空のElement（複数ドロップ対応）
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.PrefixLabel(L10N.Exporter.AvatarLabel(_avatarPrefabs.Count + 1));

            var lastFieldRect = EditorGUILayout.GetControlRect(GUILayout.ExpandWidth(true));
            var handled = HandleMultipleObjectDrop(lastFieldRect);

            if (!handled)
            {
                var picked = (GameObject) EditorGUI.ObjectField(lastFieldRect, null, typeof(GameObject), true);
                if (picked is not null)
                {
                    AddUniqueGameObject(picked);
                    GUI.FocusControl(null);
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        private void RemoveLastOrSelected()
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
        }

        private bool HandleMultipleObjectDrop(Rect dropRect)
        {
            var e = Event.current;
            if (!dropRect.Contains(e.mousePosition)) return false;

            if (e.type != EventType.DragUpdated && e.type != EventType.DragPerform) return false;

            var draggedObjects = DragAndDrop.objectReferences
                .OfType<GameObject>()
                .ToList();

            if (draggedObjects.Count <= 1) return false;

            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

            if (e.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                foreach (var go in draggedObjects)
                {
                    AddUniqueGameObject(go);
                }

                e.Use();
            }

            return true;
        }

        private void AddUniqueGameObject(GameObject go)
        {
            if (!_avatarPrefabs.Contains(go))
            {
                _avatarPrefabs.Add(go);
            }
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