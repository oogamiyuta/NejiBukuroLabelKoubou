# ネジ袋ラベル工房 (無料版)

分解した家具のネジ袋にQRラベル。組み立てる時に迷子になりません。

家具を分解したとき、ネジや金具を入れた袋ごとに番号・家具・部位・パーツ内容を登録し、QRコード付きラベルを1枚ずつすぐ印刷できます。QRコードにはパーツ内容と組み立てメモが入っているので、引っ越し先でスマホで読むだけで、どのネジがどこ用かすぐ分かります。

## 機能
- ラベル登録・編集・検索・削除(プレビュー付き確認、「元に戻す」対応)
- QRコードプレビューとラベル1枚の即印刷
- ラベル画像(PNG)保存(同名ファイルは上書きしません)
- 画面下部に自社広告バナー(通信なし、有料版では非表示)

## 使い方
1. 家具・部位・家具名・ネジ・パーツ内容を入力して「追加・更新」
2. 一覧から選ぶとQRプレビューが表示されます
3. 「ラベル印刷(1枚)」で印刷して貼ります。QRコードはスマホのカメラで読めます

## 動作環境
- Windows 10/11(64bit)
- .NET 10 Desktop Runtime(x64)

## データ保存先
`%AppData%\NejiBukuroLabelKoubou\labels.json`(無料版・有料版共通、外部送信なし)

## 開発
- VB.NET / net10.0-windows / WinForms、ロジック(Core)とUIを分離
- 自動検証: `NejiBukuroLabelKoubou.exe --selftest selftest-output`
- インストーラー: `Installer\build.ps1` の後に Inno Setup で `Installer\NejiBukuroLabelKoubou.iss` をコンパイル

## ライセンス
GPL-3.0(LICENSE参照)。有料版では一括印刷・プリセット・CSV/PDF出力・バックアップが使えます。
QRコード生成に QRCoder(MIT)を使用しています。詳細は THIRD-PARTY-NOTICES.md。
