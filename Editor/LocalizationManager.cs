using UnityEditor;

namespace Fara.FaraMultiAvatarExporter.Editor
{
    /// <summary>
    /// 多言語対応を管理するクラス
    /// </summary>
    public static class LocalizationManager
    {
        private const string LanguagePrefKey = "Fara_AvatarMultiExporter_Language";
        private static bool? _isJapanese;

        /// <summary>
        /// 現在の言語が日本語かどうか
        /// </summary>
        public static bool IsJapanese
        {
            get
            {
                _isJapanese ??= EditorPrefs.GetBool(LanguagePrefKey, true);
                return _isJapanese.Value;
            }
            set
            {
                _isJapanese = value;
                EditorPrefs.SetBool(LanguagePrefKey, value);
            }
        }

        /// <summary>
        /// 日本語と英語のテキストから適切な方を返す
        /// </summary>
        public static string Get(string japanese, string english)
        {
            return IsJapanese ? japanese : english;
        }
    }

    /// <summary>
    /// UI関連の多言語テキスト
    /// </summary>
    public static class L10N
    {
        public static string Complete => LocalizationManager.Get("完了", "Complete");
        public static string ProcessFinished => LocalizationManager.Get("処理が終了しました", "Process finished.");

        public static class Exporter
        {
            public static string WindowTitle => "AvatarMultiExporter";
            public static string Language => LocalizationManager.Get("言語 / Language", "Language / 言語");
            public static string AvatarSettings => LocalizationManager.Get("アバター設定", "Avatar Settings");
            public static string ExportSettings => LocalizationManager.Get("書き出し設定", "Export Settings");
            public static string LiltoonExportPath => LocalizationManager.Get("lilToon用 出力先", "lilToon Export Folder");
            public static string MToonExportPath => LocalizationManager.Get("MToon用 出力先", "MToon Export Folder");
            public static string ExecuteButton => LocalizationManager.Get("一括処理してエクスポート", "Process and Export All");
            public static string AvatarCount => LocalizationManager.Get("件数", "Count");

            public static string AvatarLabel(int index) =>
                LocalizationManager.Get($"アバター {index}", $"Avatar {index}");

            public static string Processing(string name, int current, int total) =>
                LocalizationManager.Get($"{name} を処理中... ({current}/{total})",
                    $"Processing {name}... ({current}/{total})");
        }
    }
}