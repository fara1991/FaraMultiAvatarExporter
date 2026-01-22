using System;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Fara.FaraAvatarMultiExporter.Editor;
using NUnit.Framework;

namespace Fara.FaraAvatarMultiExporter.Tests.Editor
{
    [TestFixture]
    public class LocalizationManagerTests
    {
        [Test]
        public void L10N_AllParameters_ReturnJapanese()
        {
            AssertAllL10NProperties(true);
        }

        [Test]
        public void L10N_AllParameters_ReturnEnglish()
        {
            AssertAllL10NProperties(false);
        }

        [Test]
        public void L10N_Methods_ShouldReturnExpectedStrings()
        {
            // 日本語モード
            LocalizationManager.IsJapanese = true;
            Assert.AreEqual("アバター 1", L10N.Exporter.AvatarLabel(1));
            Assert.AreEqual("AvatarA を処理中... (1/5)", L10N.Exporter.Processing("AvatarA", 1, 5));
            Assert.AreEqual("完了", L10N.Complete);

            // 英語モード
            LocalizationManager.IsJapanese = false;
            Assert.AreEqual("Avatar 1", L10N.Exporter.AvatarLabel(1));
            Assert.AreEqual("Processing AvatarA... (1/5)", L10N.Exporter.Processing("AvatarA", 1, 5));
            Assert.AreEqual("Complete", L10N.Complete);
        }

        /// <summary>
        /// L10N内のすべての静的文字列プロパティを再帰的にチェックします
        /// </summary>
        private static void AssertAllL10NProperties(bool expectJapanese)
        {
            LocalizationManager.IsJapanese = expectJapanese;

            var l10NType = typeof(L10N);
            CheckPropertiesRecursive(l10NType, expectJapanese);

            // 整合性チェック（書式指定子の不一致など）は1回実行すれば十分
            if (expectJapanese) AssertConsistencyRecursive(l10NType);
        }

        private static void CheckPropertiesRecursive(Type type, bool expectJapanese)
        {
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Static);
            foreach (var prop in properties)
            {
                if (prop.PropertyType != typeof(string)) continue;

                var value = (string)prop.GetValue(null);

                // WindowTitle は言語共通のためスキップ
                if (prop.Name == "WindowTitle") continue;

                Assert.IsFalse(string.IsNullOrEmpty(value), $"Property {type.Name}.{prop.Name} is empty");

                if (expectJapanese) continue;
                
                // 英語モードの時、日本語文字が含まれていないかチェック
                // Language プロパティのように「言語 / Language」と併記するものは除外
                if (prop.Name == "Language") continue;

                var hasJapanese = Regex.IsMatch(value, @"[\u3040-\u309F\u30A0-\u30FF\u4E00-\u9FFF]");
                Assert.IsFalse(hasJapanese, $"Property {type.Name}.{prop.Name} contains Japanese characters: {value}");
            }

            // ネストされたクラスを再帰的に探索
            var nestedTypes = type.GetNestedTypes(BindingFlags.Public | BindingFlags.Static);
            foreach (var nestedType in nestedTypes)
            {
                CheckPropertiesRecursive(nestedType, expectJapanese);
            }
        }

        private static void AssertConsistencyRecursive(Type type)
        {
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Static);
            foreach (var prop in properties)
            {
                if (prop.PropertyType != typeof(string)) continue;
                if (prop.Name == "WindowTitle") continue;

                LocalizationManager.IsJapanese = true;
                var jpVal = (string)prop.GetValue(null);
                LocalizationManager.IsJapanese = false;
                var enVal = (string)prop.GetValue(null);

                var context = $"{type.Name}.{prop.Name}";

                // プレースホルダー {0} などの一致確認
                var jpMatches = Regex.Matches(jpVal, @"\{(\d+)\}");
                var enMatches = Regex.Matches(enVal, @"\{(\d+)\}");
                var jpIndices = jpMatches.Select(m => m.Groups[1].Value).Distinct().OrderBy(v => v).ToList();
                var enIndices = enMatches.Select(m => m.Groups[1].Value).Distinct().OrderBy(v => v).ToList();

                Assert.AreEqual(jpIndices, enIndices, $"Placeholders mismatch in {context}\nJP: {jpVal}\nEN: {enVal}");
            }

            foreach (var nestedType in type.GetNestedTypes(BindingFlags.Public | BindingFlags.Static))
            {
                AssertConsistencyRecursive(nestedType);
            }
        }
    }
}