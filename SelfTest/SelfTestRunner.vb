
Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Linq

' selftest: ダミーデータのみで自動検証。全合格で終了コード0。
Public Module SelfTestRunner
    Private _pass As Integer = 0
    Private _fail As Integer = 0
    Private ReadOnly _lines As New List(Of String)()

    Private Sub Check(name As String, cond As Boolean)
        If cond Then
            _pass += 1
            _lines.Add("PASS: " & name)
        Else
            _fail += 1
            _lines.Add("FAIL: " & name)
        End If
    End Sub

    Public Function Run(outDir As String) As Integer
        Directory.CreateDirectory(outDir)
        Dim demo = ProductInfo.DemoItems()
        Check("デモデータが4件", demo.Count = 4)
        Check("デモデータ検証エラーなし",
              demo.All(Function(x) LabelEngine.Validate(x, demo).Count = 0))
        Dim empty As New LabelItem()
        Check("空タイトルは検証エラー", LabelEngine.Validate(empty, demo).Count >= 2)
        Dim dup = demo(0).CloneItem()
        dup.Id = Guid.NewGuid().ToString("N")
        Check("番号重複は検証エラー",
              LabelEngine.Validate(dup, demo).Any(Function(e) e.Contains("既に使われています")))
        Check("次番号が連番になる",
              LabelEngine.NextCode(demo, ProductInfo.CodePrefix) =
              ProductInfo.CodePrefix & "-005")
        Check("空一覧の次番号は001",
              LabelEngine.NextCode(New List(Of LabelItem)(), ProductInfo.CodePrefix) =
              ProductInfo.CodePrefix & "-001")
        Check("検索で絞り込める", LabelEngine.Search(demo, demo(1).Title).Count >= 1)
        Check("検索なしは全件・番号順",
              LabelEngine.Search(demo, "").Count = 4 AndAlso
              LabelEngine.Search(demo, "")(0).Code = demo(0).Code)
        Check("存在しない語は0件", LabelEngine.Search(demo, "存在しない語XYZ").Count = 0)

        Dim payload = LabelEngine.BuildPayload(demo(0))
        Check("QRペイロードに番号と詳細が入る",
              payload.Contains(demo(0).Code) AndAlso payload.Contains(demo(0).Detail))
        Dim parsed = LabelEngine.ParsePayload(payload)
        Check("QRペイロード往復(番号・名前・詳細・注意)",
              parsed.Code = demo(0).Code AndAlso parsed.Title = demo(0).Title AndAlso
              parsed.Detail = demo(0).Detail AndAlso parsed.Flag = demo(0).Flag)

        Dim png = QrRenderer.CreatePngBytes(payload, 6)
        Check("QR PNGが生成できる(署名確認)",
              png.Length > 100 AndAlso png(0) = &H89 AndAlso png(1) = &H50)
        Using bmp = QrRenderer.CreateBitmap(payload, 4)
            Check("QR画像サイズが正方形", bmp.Width = bmp.Height AndAlso bmp.Width > 50)
        End Using
        Using label = LabelRenderer.RenderLabel(demo(0), 1400, 700)
            Check("ラベル画像が指定サイズ", label.Width = 1400 AndAlso label.Height = 700)
            label.Save(Path.Combine(outDir, "selftest-label.png"), Imaging.ImageFormat.Png)
        End Using
        Using sheet = LabelRenderer.RenderSheet(demo, 2, 4)
            Check("シート画像がA4相当", sheet.Width = 2480 AndAlso sheet.Height = 3508)
        End Using
        Dim cells = LabelEngine.ComputeCells(2480, 3508, 2, 4, 90, 40)
        Check("面付けセルが8個", cells.Count = 8)
        Dim overlap = False
        For i = 0 To cells.Count - 1
            For j = i + 1 To cells.Count - 1
                If cells(i).IntersectsWith(cells(j)) Then overlap = True
            Next
        Next
        Check("面付けセルが重ならない", Not overlap)
        Check("不正な列数は空", LabelEngine.ComputeCells(100, 100, 0, 4, 10, 5).Count = 0)

        Dim storePath = Path.Combine(outDir, "selftest-labels.json")
        LabelStore.Save(storePath, demo)
        Dim loaded = LabelStore.Load(storePath)
        Check("JSON保存・読み込み往復",
              loaded.Count = 4 AndAlso loaded(0).Title = demo(0).Title)
        Check("存在しないファイルは空一覧",
              LabelStore.Load(Path.Combine(outDir, "no-such.json")).Count = 0)
        Dim json = LabelStore.ToJson(demo)
        Check("JSON文字列往復(元に戻す用)", LabelStore.FromJson(json).Count = 4)

        Dim existing = Path.Combine(outDir, "unique.txt")
        File.WriteAllText(existing, "x")
        Dim uniq = LabelEngine.UniquePath(existing)
        Check("同名ファイルは上書きしないパスになる",
              uniq <> existing AndAlso Not File.Exists(uniq))
        Check("未存在パスはそのまま",
              LabelEngine.UniquePath(Path.Combine(outDir, "new-file.txt")) =
              Path.Combine(outDir, "new-file.txt"))

        Check("自社広告バナーの項目が妥当",
              HouseAds.Validate(HouseAds.CommonItems()).Count = 0)
        Check("無料版フラグ", Edition.IsPro = False)

        _lines.Add("RESULT: " & _pass.ToString() & "/" & (_pass + _fail).ToString() &
                   If(_fail = 0, " ALL PASS", " FAILURES=" & _fail.ToString()))
        File.WriteAllLines(Path.Combine(outDir, "selftest-report.txt"), _lines,
                           New Text.UTF8Encoding(False))
        For Each line In _lines
            Console.WriteLine(line)
        Next
        Return If(_fail = 0, 0, 1)
    End Function
End Module
