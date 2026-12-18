# サードパーティ表記 / ライブラリ選定の判断

## 使用ライブラリ

### QRCoder 1.4.3 (QRコード生成)
- ライセンス: MIT License(商用販売可、再配布可、著作権表示の保持が必要)
- 出典: https://github.com/Shane32/QRCoder (NuGet: QRCoder)
- Copyright (c) Raffael Herrmann ほか QRCoder contributors

判断: QRコード生成は自前実装だと読み取り互換性の検証コストが高いため、
MITで商用販売に問題のないQRCoderを採用しました。AGPL等のコピーレフト系
ライブラリは有料版(EULA・商用販売)と衝突し得るため採用していません。

## その他

- 画面・JSON保存・印刷・PDF生成は .NET 10 標準ライブラリと自前実装のみです。
- ラベルデータは利用者のPC内(`%AppData%\NejiBukuroLabelKoubou\`)にのみ保存されます。
- 外部送信・API接続は行いません(無料版の自社広告バナーは通信せず、
  クリックしたときだけブラウザでリンク先を開きます)。
