using UnityEngine;

namespace Fara.FaraAvatarMultiExporter.Editor
{
    public class MaterialModifier
    {
        private readonly int _mainTexShader;
        private readonly int _colorShader;
        private readonly int _bumpMapShader;
        private readonly int _cullModeShader;
        private readonly int _shadeColor;
        private readonly int _blendMode;
        private readonly int _srcBlend;
        private readonly int _dstBlend;
        private readonly int _zWrite;
        private readonly int _shadeTexture;
        private readonly int _useMain2ndTex;
        private readonly int _useMain3rdTex;
        private readonly int _useEmission2nd;
        private readonly int _rimColor;

        public MaterialModifier()
        {
            _mainTexShader = Shader.PropertyToID("_MainTex");
            _colorShader = Shader.PropertyToID("_Color");
            _bumpMapShader = Shader.PropertyToID("_BumpMap");
            _cullModeShader = Shader.PropertyToID("_CullMode");
            _shadeColor = Shader.PropertyToID("_ShadeColor");
            _blendMode = Shader.PropertyToID("_BlendMode");
            _srcBlend = Shader.PropertyToID("_SrcBlend");
            _dstBlend = Shader.PropertyToID("_DstBlend");
            _zWrite = Shader.PropertyToID("_ZWrite");
            _shadeTexture = Shader.PropertyToID("_ShadeTexture");
            _useMain2ndTex = Shader.PropertyToID("_UseMain2ndTex");
            _useMain3rdTex = Shader.PropertyToID("_UseMain3rdTex");
            _useEmission2nd = Shader.PropertyToID("_UseEmission2nd");
            _rimColor = Shader.PropertyToID("_RimColor");
        }
        
        public void ApplyLilToonSettings(GameObject root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                var mats = r.sharedMaterials;
                for (var j = 0; j < mats.Length; j++)
                {
                    if (mats[j] is null || !mats[j].shader.name.Contains("lilToon")) continue;

                    var m = new Material(mats[j]);
                    if (m.HasProperty(_useMain2ndTex)) m.SetFloat(_useMain2ndTex, 0);
                    if (m.HasProperty(_useMain3rdTex)) m.SetFloat(_useMain3rdTex, 0);
                    if (m.HasProperty(_useEmission2nd)) m.SetFloat(_useEmission2nd, 0);
                    mats[j] = m;
                }

                r.sharedMaterials = mats;
            }
        }

        public void ApplyMToonSettings(GameObject root, Shader mToonShader)
        {
            var renderers = root.GetComponentsInChildren<Renderer>(true);
            foreach (var renderer in renderers)
            {
                var materials = renderer.sharedMaterials;
                for (var j = 0; j < materials.Length; j++)
                {
                    if (materials[j] is null) continue;

                    var sourceMat = materials[j];
                    var newMat = new Material(mToonShader) {name = sourceMat.name + "_MToon"};

                    if (sourceMat.HasProperty(_mainTexShader))
                        newMat.SetTexture(_mainTexShader, sourceMat.GetTexture(_mainTexShader));
                    if (sourceMat.HasProperty(_colorShader))
                        newMat.SetColor(_colorShader, sourceMat.GetColor(_colorShader));
                    if (sourceMat.HasProperty(_bumpMapShader))
                        newMat.SetTexture(_bumpMapShader, sourceMat.GetTexture(_bumpMapShader));

                    if (newMat.HasProperty(_shadeColor))
                        newMat.SetColor(_shadeColor, Color.white);

                    var matName = newMat.name;
                    // 共通アバター素体用設定
                    if (matName.Contains("fairy wing material 4") ||
                        matName.Contains("wing wire mat") ||
                        matName.Contains("fairy wing material 3")
                       )
                    {
                        if (newMat.HasProperty(_blendMode))
                        {
                            newMat.SetFloat(_blendMode, 2.0f); 
                            newMat.SetInt(_srcBlend, (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                            newMat.SetInt(_dstBlend, (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                            newMat.SetInt(_zWrite, 0);
                            newMat.DisableKeyword("_ALPHATEST_ON");
                            newMat.EnableKeyword("_ALPHABLEND_ON");
                            newMat.renderQueue = 3000;
                        }

                        if (newMat.HasProperty(_colorShader))
                        {
                            newMat.SetColor(_colorShader,
                                matName.Contains("wing wire mat")
                                    ? new Color(192 / 255f, 160 / 255f, 1, 1)
                                    : new Color(192 / 255f, 128 / 255f, 1, 192/255f));
                        }
                        if (newMat.HasProperty(_shadeTexture)) newMat.SetTexture(_shadeTexture, newMat.GetTexture(_mainTexShader));
                        if (matName.Contains("wing wire mat")) newMat.SetColor(_rimColor, new Color(128/255f, 128/255f, 128/255f));
                    }

                    if (newMat.HasProperty(_cullModeShader)) newMat.SetInt(_cullModeShader, 0);
                    materials[j] = newMat;
                }

                renderer.sharedMaterials = materials;
            }
        }
    }
}