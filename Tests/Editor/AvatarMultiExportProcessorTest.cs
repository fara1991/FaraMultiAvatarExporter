using System.Collections.Generic;
using System.IO;
using System.Linq;
using Fara.FaraMultiAvatarExporter.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VRM;

namespace Fara.FaraMultiAvatarExporter.Tests.Editor
{
    public class AvatarMultiExportProcessorTest
    {
        private AvatarMultiExportProcessor _processor;
        private List<GameObject> _testAvatars;
        private const string BaseTempPath = "Assets/Temp/ProcessorTest";
        private const string TestModelPath = "Assets/Fara/FaraMultiAvatarExporter/Sample/mio3_avatar_tools-main/assets/blend/mio3_humanoid_base_chest_b4.blend";

        [SetUp]
        public void SetUp()
        {
            _processor = new AvatarMultiExportProcessor
            {
                ExportDirectoryLilToon = Path.Combine(BaseTempPath, "lilToon"),
                ExportDirectoryMToon = Path.Combine(BaseTempPath, "MToon")
            };

            _testAvatars = new List<GameObject>();
            for (var i = 1; i <= 2; i++)
            {
                _testAvatars.Add(CreateValidHumanoidMock($"Avatar{i}"));
            }
        }

        private static GameObject CreateValidHumanoidMock(string name)
        {
            var modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(TestModelPath);
            if (modelAsset == null) Assert.Inconclusive("Test model not found at " + TestModelPath);

            var root = Object.Instantiate(modelAsset);
            root.name = name;
            
            var animator = root.GetComponent<Animator>();
            if (!animator) animator = root.AddComponent<Animator>();
            
            var assets = AssetDatabase.LoadAllAssetsAtPath(TestModelPath);
            animator.avatar = assets.OfType<Avatar>().FirstOrDefault(avatar => avatar.isHuman);
            
            var vrmMeta = root.AddComponent<VRMMeta>();
            var metaObj = ScriptableObject.CreateInstance<VRMMetaObject>();
            metaObj.Title = name;
            metaObj.Author = "Test";
            vrmMeta.Meta = metaObj;

            return root;
        }
        
        [TearDown]
        public void TearDown()
        {
            foreach (var avatar in _testAvatars)
            {
                var vrmMeta = avatar.GetComponent<VRMMeta>();
                if (vrmMeta != null && vrmMeta.Meta != null) Object.DestroyImmediate(vrmMeta.Meta);
                Object.DestroyImmediate(avatar);
            }
            
            if (Directory.Exists(BaseTempPath))
            {
                Directory.Delete(BaseTempPath, true);
            }
            AssetDatabase.Refresh();
        }

        [Test]
        public void Execute_ShouldExportAllAvatarsToBothFolders()
        {
            // ���s
            _processor.Execute(_testAvatars);

            // ����: �e�t�H���_�ɃA�o�^�[��.vrm�����݂��邩
            foreach (var a in _testAvatars)
            {
                var lilPath = Path.Combine(_processor.ExportDirectoryLilToon, a.name + ".vrm");
                var mToonPath = Path.Combine(_processor.ExportDirectoryMToon, a.name + ".vrm");

                Assert.IsTrue(File.Exists(lilPath), $"lilToon VRM missing: {lilPath}");
                Assert.IsTrue(File.Exists(mToonPath), $"MToon VRM missing: {mToonPath}");
            }
        }
    }
}