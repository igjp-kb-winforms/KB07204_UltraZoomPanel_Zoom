# UltraZoomPanel ズーム機能の利用

UltraZoomPanel のズーム機能を、コードから制御するサンプルです。
`UltraZoomPanel` は、配下のコントロールをズーム表示します。Ctrl キーを押しながらマウスホイールを回すと操作できますが、`ZoomProperties` を使えばプログラムからも制御できます。

詳しい解説は、KB 記事「[UltraZoomPanel ズーム機能の利用](https://kb.jp.infragistics.com/?p=7204)」を参照してください。

## ポイント

- [Form1.cs](UltraZoomPanel_Demo/Form1.cs): ボタンのクリックで、`ZoomProperties.ZoomFactor` に 1.5 を設定して拡大し、`ZoomProperties.Reset` でズームをリセットしています。

## 実行方法

Visual Studio でソリューション `UltraZoomPanel_Demo.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics Windows Forms v21.1 (Infragistics4.Win.Misc.v21.1 など) を参照しています。参照先の DLL は含まれていないため、Infragistics Ultimate UI for Windows Forms をインストールしたうえで、参照を解決してください。
作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
