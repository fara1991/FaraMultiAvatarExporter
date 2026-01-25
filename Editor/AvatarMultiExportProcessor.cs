using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using VRM;

namespace Fara.FaraMultiAvatarExporter.Editor
{
    /// <summary>
    /// エクスポートの具体的なロジックを担うクラス。
    /// EditorWindowから独立しているため、テストコードから呼び出し可能です。
    /// </summary>
    public class AvatarMultiExportProcessor
    {
        private readonly MaterialModifier _modifier = new();
        public string ExportDirectoryLilToon { get; set; } = "Assets/Fara/Export/lilToon";
        public string ExportDirectoryMToon { get; set; } = "Assets/Fara/Export/MToon";

        public void Execute(List<GameObject> avatarPrefabs)
        {
            var validAvatars = avatarPrefabs.FindAll(a => a != null);
            var mToonShader = Shader.Find("VRM/MToon");

            var settings = ScriptableObject.CreateInstance<VRMExportSettings>();
            settings.PoseFreeze = true;

            try
            {
                foreach (var sourceAvatar in validAvatars)
                {
                    var vrmMeta = sourceAvatar.GetComponent<VRMMeta>();
                    var metaObject = vrmMeta?.Meta;

                    // lilToon Process
                    var lilAvatar = Object.Instantiate(sourceAvatar);
                    lilAvatar.name = sourceAvatar.name;
                    _modifier.ApplyLilToonSettings(lilAvatar);
                    VrmExportService.Export(lilAvatar, ExportDirectoryLilToon, metaObject, settings);
                    Object.DestroyImmediate(lilAvatar);

                    // MToon Process
                    var mToonAvatar = Object.Instantiate(sourceAvatar);
                    mToonAvatar.name = sourceAvatar.name;
                    _modifier.ApplyMToonSettings(mToonAvatar, mToonShader);
                    VrmExportService.Export(mToonAvatar, ExportDirectoryMToon, metaObject, settings);
                    Object.DestroyImmediate(mToonAvatar);
                }
            }
            finally
            {
                Object.DestroyImmediate(settings);
                EditorUtility.ClearProgressBar();
                AssetDatabase.Refresh();
            }
        }
    }
}