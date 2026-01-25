# FaraMultiAvatarExporter

Unity上で複数のアバターをVRM形式で一括エクスポートするためのエディタ拡張ツールです。
特に lilToon や MToon を使用しているアバターの最適化設定を適用した状態で、複数の出力先へ一括書き出しを行うことができます。

### 主な機能

- **一括エクスポート**: 複数のアバタープレハブを指定し、一度の操作で全てエクスポートします。
- **シェーダー設定の自動調整**:
    - **lilToon**: 不要なレイヤー（Main2nd, Main3rd, Emission2nd）を無効化して書き出します。
    - **MToon**: lilToonなどのシェーダーをMToonへ自動変換して書き出します。
- **マルチパス出力**: lilToon用、MToon用など、用途に合わせた異なるディレクトリへの同時出力が可能です。
- **多言語対応**: 日本語と英語のUI切り替えに対応しています。

### 使い方

1. Unityメニューの `FaraScripts` -> `AvatarMultiExporter` を選択してウィンドウを開きます。
2. `Avatar Settings` でエクスポートしたいアバターのプレハブをリストに追加します。
    - 複数ファイルを一括でドラッグ＆ドロップして追加することも可能です。
3. `Export Settings` で出力先フォルダを指定します。
4. `Process and Export All` ボタンを押すと、エクスポート処理が開始されます。

### 動作環境

- Unity 2019.4 以降
- VRM 0.x (UniVRM)
- lilToon (任意)

### ライセンス

[LICENSE](LICENSE) ファイルをご確認ください。