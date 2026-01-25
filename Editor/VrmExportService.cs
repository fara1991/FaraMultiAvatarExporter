using System.Diagnostics.CodeAnalysis;
using System.IO;
using UnityEditor;
using UnityEngine;
using VRM;

namespace Fara.FaraMultiAvatarExporter.Editor
{
    [ExcludeFromCodeCoverage]
    public static class VrmExportService
    {
        public static void Export(GameObject root, string exportDirectory, VRMMetaObject meta, VRMExportSettings settings)
        {
            if (!Directory.Exists(exportDirectory)) Directory.CreateDirectory(exportDirectory);
            var path = Path.Combine(exportDirectory, $"{root.name}.vrm");

            var bytes = VRMEditorExporter.Export(root, meta, settings);
            if (bytes is not {Length: > 0}) return;
            
            File.WriteAllBytes(path, bytes);
            Debug.Log($"Successfully exported: {path}");

            var fullPath = Path.GetFullPath(path).Replace("\\", "/");
            var projectPath = Path.GetFullPath(Application.dataPath + "/..").Replace("\\", "/");
            if (!fullPath.StartsWith(projectPath)) return;
                
            var relativePath = fullPath[(projectPath.Length + 1)..];
            AssetDatabase.ImportAsset(relativePath);
        }
    }
}