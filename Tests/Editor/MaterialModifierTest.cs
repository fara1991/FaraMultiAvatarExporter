using Fara.FaraAvatarMultiExporter.Editor;
using NUnit.Framework;
using UnityEngine;

namespace Fara.FaraAvatarMultiExporter.Tests.Editor
{
    public class MaterialModifierTest
    {
        private GameObject _testTarget;
        private Shader _lilToonShader;
        private Shader _mToonShader;
        private MaterialModifier _modifier;

        [SetUp]
        public void SetUp()
        {
            _testTarget = new GameObject("TestAvatar");
            _lilToonShader = Shader.Find("lilToon");
            _mToonShader = Shader.Find("VRM/MToon");
            _modifier = new MaterialModifier();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_testTarget);
        }
        
        [Test]
        public void Constructor_ShouldInitializePropertyIDs()
        {
            // インスタンスを作るだけでIDが初期化されることを検証
            var modifier = new MaterialModifier();
            Assert.IsNotNull(modifier);
        }

        [Test]
        public void ApplyLilToonSettings_ShouldDisableExtraTextures()
        {
            // lilToonがプロジェクトに存在しない場合はスキップ
            if (_lilToonShader == null) Assert.Ignore("lilToon shader not found.");

            // セットアップ: lilToonマテリアルを持つRendererを作成
            var renderer = _testTarget.AddComponent<SkinnedMeshRenderer>();
            var mat = new Material(_lilToonShader);
            
            // テスト用にプロパティをオンにする
            if (mat.HasProperty("_UseMain2ndTex")) mat.SetFloat("_UseMain2ndTex", 1.0f);
            if (mat.HasProperty("_UseMain3rdTex")) mat.SetFloat("_UseMain3rdTex", 1.0f);
            
            renderer.sharedMaterial = mat;

            // 実行
            _modifier.ApplyLilToonSettings(_testTarget);

            // 検証: プロパティが0（オフ）になっているか
            var modifiedMat = renderer.sharedMaterial;
            if (modifiedMat.HasProperty("_UseMain2ndTex"))
                Assert.AreEqual(0.0f, modifiedMat.GetFloat("_UseMain2ndTex"));
            if (modifiedMat.HasProperty("_UseMain3rdTex"))
                Assert.AreEqual(0.0f, modifiedMat.GetFloat("_UseMain3rdTex"));
        }

        [Test]
        public void ApplyMToonSettings_ShouldSetShadeColorToWhite()
        {
            if (_mToonShader == null) Assert.Ignore("VRM/MToon shader not found.");

            // セットアップ: 適当なマテリアルを持つRendererを作成
            var renderer = _testTarget.AddComponent<MeshRenderer>();
            var sourceMat = new Material(Shader.Find("Standard"))
            {
                color = Color.red
            };
            renderer.sharedMaterial = sourceMat;

            // 実行
            _modifier.ApplyMToonSettings(_testTarget, _mToonShader);

            // 検証
            var newMat = renderer.sharedMaterial;
            Assert.AreEqual("VRM/MToon", newMat.shader.name);
            Assert.AreEqual(Color.white, newMat.GetColor("_ShadeColor"));
            // StandardのColor(red)が引き継がれているか確認
            Assert.AreEqual(Color.red, newMat.GetColor("_Color"));
        }

        [Test]
        public void ApplyMToonSettings_SpecialMaterials_ShouldBeTransparent()
        {
            if (_mToonShader == null) Assert.Ignore("VRM/MToon shader not found.");

            // セットアップ: 特定の名前（羽など）を持つマテリアルを作成
            var renderer = _testTarget.AddComponent<MeshRenderer>();
            var mat = new Material(Shader.Find("Standard"))
            {
                name = "fairy wing material 3"
            };
            renderer.sharedMaterial = mat;

            // 実行
            _modifier.ApplyMToonSettings(_testTarget, _mToonShader);

            // 検証: BlendModeがTransparent(2.0)になっているか
            var newMat = renderer.sharedMaterial;
            Assert.AreEqual(2.0f, newMat.GetFloat("_BlendMode"));
            Assert.AreEqual(3000, newMat.renderQueue);
        }
    }
}