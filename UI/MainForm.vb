
Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Linq
Imports System.Windows.Forms

' メイン画面。ロジックはCore側に分離し、ここは表示と操作のみ。
Public Class MainForm
    Inherits Form

    Private _items As New List(Of LabelItem)()
    Private ReadOnly _undoStack As New Stack(Of String)()
    Private _loading As Boolean = False

    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _txtCode As New TextBox()
    Private ReadOnly _txtTitle As New TextBox()
    Private ReadOnly _cmbCategory As New ComboBox()
    Private ReadOnly _txtDetail As New TextBox()
    Private ReadOnly _txtNote As New TextBox()
    Private ReadOnly _chkFlag As New CheckBox()
    Private ReadOnly _txtSearch As New TextBox()
    Private ReadOnly _picQr As New PictureBox()
    Private ReadOnly _status As New Label()


    Public Sub New()
        Text = Edition.AppName & " v" & Edition.VersionText
        Width = 1060
        Height = 760
        StartPosition = FormStartPosition.CenterScreen
        Font = New Font("Yu Gothic UI", 10)
        BuildUi()
        _items = LabelStore.Load(LabelStore.DefaultPath())
        RefreshGrid()
        ClearInputs()
        SetStatus(_items.Count.ToString() & "件のラベルを読み込みました")
    End Sub

    Private Function MkButton(text As String, x As Integer, y As Integer, w As Integer,
                              handler As EventHandler) As Button
        Dim b As New Button With {.Text = text, .Left = x, .Top = y, .Width = w, .Height = 34}
        AddHandler b.Click, handler
        Controls.Add(b)
        Return b
    End Function

    Private Function MkLabel(text As String, x As Integer, y As Integer) As Label
        Dim l As New Label With {.Text = text, .Left = x, .Top = y, .AutoSize = True}
        Controls.Add(l)
        Return l
    End Function

    Private Sub BuildUi()
        MkLabel(ProductInfo.Tagline, 16, 10)
        _txtSearch.SetBounds(16, 40, 260, 28)
        _txtSearch.PlaceholderText = "検索(番号・名前・中身など)"
        Controls.Add(_txtSearch)
        MkButton("検索", 284, 38, 80, Sub(s, e) RefreshGrid())
        MkButton("全件表示", 372, 38, 90, Sub(s, e)
                                              _txtSearch.Text = ""
                                              RefreshGrid()
                                          End Sub)

        _grid.SetBounds(16, 84, 540, 470)
        _grid.ReadOnly = True
        _grid.AllowUserToAddRows = False
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        _grid.MultiSelect = False
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        _grid.Columns.Add("Code", "番号")
        _grid.Columns.Add("Title", ProductInfo.TitleLabel)
        _grid.Columns.Add("Category", ProductInfo.CategoryLabel)
        _grid.Columns.Add("Detail", ProductInfo.DetailLabel)
        _grid.Columns.Add("Flag", ProductInfo.FlagLabel)
        _grid.Columns(0).FillWeight = 72
        _grid.Columns(4).FillWeight = 45
        AddHandler _grid.SelectionChanged, Sub(s, e) OnGridSelection()
        Controls.Add(_grid)

        Dim x = 576
        MkLabel("番号", x, 84)
        _txtCode.SetBounds(x + 120, 80, 180, 28)
        Controls.Add(_txtCode)
        MkLabel(ProductInfo.TitleLabel, x, 122)
        _txtTitle.SetBounds(x + 120, 118, 310, 28)
        Controls.Add(_txtTitle)
        MkLabel(ProductInfo.CategoryLabel, x, 160)
        _cmbCategory.SetBounds(x + 120, 156, 310, 28)
        _cmbCategory.DropDownStyle = ComboBoxStyle.DropDown
        For Each c In ProductInfo.CategorySuggestions
            _cmbCategory.Items.Add(c)
        Next
        Controls.Add(_cmbCategory)
        MkLabel(ProductInfo.DetailLabel, x, 198)
        _txtDetail.SetBounds(x + 120, 194, 310, 74)
        _txtDetail.Multiline = True
        Controls.Add(_txtDetail)
        MkLabel(ProductInfo.NoteLabel, x, 280)
        _txtNote.SetBounds(x + 120, 276, 310, 28)
        Controls.Add(_txtNote)
        _chkFlag.Text = ProductInfo.FlagLabel
        _chkFlag.SetBounds(x + 120, 312, 300, 28)
        Controls.Add(_chkFlag)

        _picQr.SetBounds(x + 120, 348, 190, 190)
        _picQr.SizeMode = PictureBoxSizeMode.Zoom
        _picQr.BorderStyle = BorderStyle.FixedSingle
        Controls.Add(_picQr)
        MkLabel("QRプレビュー", x, 348)
        AddHandler _txtCode.TextChanged, Sub(s, e) UpdateQrPreview()
        AddHandler _txtTitle.TextChanged, Sub(s, e) UpdateQrPreview()
        AddHandler _txtDetail.TextChanged, Sub(s, e) UpdateQrPreview()

        MkButton("新規(次の番号)", 16, 566, 150, Sub(s, e) ClearInputs())
        MkButton("追加・更新", 174, 566, 120, Sub(s, e) SaveCurrent())
        MkButton("削除", 302, 566, 90, Sub(s, e) DeleteCurrent())
        MkButton("元に戻す", 400, 566, 110, Sub(s, e) Undo())
        MkButton("ラベル印刷(1枚)", 518, 566, 160, Sub(s, e) PrintSingle())
        MkButton("ラベル画像を保存", 686, 566, 170, Sub(s, e) SaveLabelPng())

        _status.SetBounds(16, 612, 1100, 26)
        _status.ForeColor = Color.FromArgb(70, 70, 70)
        Controls.Add(_status)
        Dim adItems As New List(Of HouseAdItem) From {
            New HouseAdItem("有料版は一括印刷・プリセット・CSV/PDF出力対応(980円) BOOTHで見る",
                            "https://yuta-vtuber.booth.pm/")}
        adItems.AddRange(HouseAds.CommonItems())
        Controls.Add(New HouseAdBanner(adItems))
    End Sub

    Private Sub SetStatus(msg As String)
        _status.Text = msg
    End Sub

    Public Sub LoadDemoData()
        _items = ProductInfo.DemoItems()
        RefreshGrid()
        If _grid.Rows.Count > 0 Then _grid.Rows(0).Selected = True
        OnGridSelection()
        SetStatus("デモデータを表示しています(保存はされていません)")
    End Sub

    Private Sub RefreshGrid()
        Dim view = LabelEngine.Search(_items, _txtSearch.Text)
        _loading = True
        _grid.Rows.Clear()
        For Each it In view
            Dim rowIdx = _grid.Rows.Add(it.Code, it.Title, it.Category, it.Detail,
                                        If(it.Flag, "★", ""))
            _grid.Rows(rowIdx).Tag = it.Id
        Next
        _loading = False
    End Sub

    Private Function SelectedItem() As LabelItem
        If _grid.CurrentRow Is Nothing OrElse _grid.CurrentRow.Tag Is Nothing Then Return Nothing
        Dim id = CStr(_grid.CurrentRow.Tag)
        Return _items.FirstOrDefault(Function(x) x.Id = id)
    End Function

    Private Sub OnGridSelection()
        If _loading Then Return
        Dim it = SelectedItem()
        If it Is Nothing Then Return
        _txtCode.Text = it.Code
        _txtTitle.Text = it.Title
        _cmbCategory.Text = it.Category
        _txtDetail.Text = it.Detail
        _txtNote.Text = it.Note
        _chkFlag.Checked = it.Flag
        UpdateQrPreview()
    End Sub

    Private Function CurrentFromInputs(existing As LabelItem) As LabelItem
        Dim it = If(existing Is Nothing, New LabelItem(), existing.CloneItem())
        it.Code = _txtCode.Text.Trim()
        it.Title = _txtTitle.Text.Trim()
        it.Category = _cmbCategory.Text.Trim()
        it.Detail = _txtDetail.Text.Trim()
        it.Note = _txtNote.Text.Trim()
        it.Flag = _chkFlag.Checked
        Return it
    End Function

    Private Sub PushUndo()
        _undoStack.Push(LabelStore.ToJson(_items))
        If _undoStack.Count > 50 Then
            Dim arr = _undoStack.ToArray()
            _undoStack.Clear()
            For i = Math.Min(49, arr.Length - 1) To 0 Step -1
                _undoStack.Push(arr(i))
            Next
        End If
    End Sub

    Private Sub Persist()
        LabelStore.Save(LabelStore.DefaultPath(), _items)
    End Sub

    Private Sub ClearInputs()
        _txtCode.Text = LabelEngine.NextCode(_items, ProductInfo.CodePrefix)
        _txtTitle.Text = ""
        _cmbCategory.Text = ""
        _txtDetail.Text = ""
        _txtNote.Text = ""
        _chkFlag.Checked = False
        _grid.ClearSelection()
        UpdateQrPreview()
        _txtTitle.Focus()
    End Sub

    Private Sub SaveCurrent()
        Dim sel = SelectedItem()
        Dim sameCode = _items.FirstOrDefault(Function(x) _
            String.Equals(x.Code, _txtCode.Text.Trim(), StringComparison.OrdinalIgnoreCase))
        Dim target = If(sel IsNot Nothing AndAlso
                        String.Equals(sel.Code, _txtCode.Text.Trim(), StringComparison.OrdinalIgnoreCase),
                        sel, sameCode)
        Dim it = CurrentFromInputs(target)
        Dim errors = LabelEngine.Validate(it, _items)
        If errors.Count > 0 Then
            MessageBox.Show(String.Join(vbLf, errors), "入力エラー",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        PushUndo()
        If target Is Nothing Then
            _items.Add(it)
            SetStatus(it.Code & " を追加しました")
        Else
            Dim idx = _items.IndexOf(target)
            _items(idx) = it
            SetStatus(it.Code & " を更新しました")
        End If
        Persist()
        RefreshGrid()
    End Sub

    Private Sub DeleteCurrent()
        Dim it = SelectedItem()
        If it Is Nothing Then
            MessageBox.Show("削除するラベルを一覧から選んでください", "確認",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim msg = "次のラベルを削除します。よろしいですか?" & vbLf & vbLf & it.Summary() &
                  vbLf & vbLf & "削除後も「元に戻す」で取り消せます。"
        If MessageBox.Show(msg, "削除の確認(プレビュー)", MessageBoxButtons.YesNo,
                           MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        PushUndo()
        _items.Remove(it)
        Persist()
        RefreshGrid()
        ClearInputs()
        SetStatus(it.Code & " を削除しました(元に戻すで取り消せます)")
    End Sub

    Private Sub Undo()
        If _undoStack.Count = 0 Then
            SetStatus("元に戻せる操作がありません")
            Return
        End If
        _items = LabelStore.FromJson(_undoStack.Pop())
        Persist()
        RefreshGrid()
        SetStatus("元に戻しました")
    End Sub

    Private Sub UpdateQrPreview()
        Try
            Dim it = CurrentFromInputs(Nothing)
            Dim bmp = QrRenderer.CreateBitmap(LabelEngine.BuildPayload(it), 6)
            Dim old = _picQr.Image
            _picQr.Image = bmp
            If old IsNot Nothing Then old.Dispose()
        Catch
        End Try
    End Sub

    Private Sub PrintSingle()
        Dim it = CurrentFromInputs(SelectedItem())
        If String.IsNullOrWhiteSpace(it.Title) Then
            MessageBox.Show(ProductInfo.TitleLabel & "を入力してください", "確認",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Using doc As New PrintDocument()
            doc.DocumentName = ProductInfo.AppTitle & " " & it.Code
            AddHandler doc.PrintPage,
                Sub(s, e)
                    Using label = LabelRenderer.RenderLabel(it, 1400, 700)
                        Dim area = e.MarginBounds
                        Dim h = CInt(area.Width * label.Height / label.Width)
                        If h > area.Height Then h = area.Height
                        e.Graphics.DrawImage(label, area.X, area.Y, area.Width, h)
                    End Using
                    e.HasMorePages = False
                End Sub
            Using dlg As New PrintDialog With {.Document = doc}
                If dlg.ShowDialog(Me) = DialogResult.OK Then doc.Print()
            End Using
        End Using
    End Sub

    Private Sub SaveLabelPng()
        Dim it = CurrentFromInputs(SelectedItem())
        If String.IsNullOrWhiteSpace(it.Title) Then
            MessageBox.Show(ProductInfo.TitleLabel & "を入力してください", "確認",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Using dlg As New SaveFileDialog With {
            .Filter = "PNG画像|*.png", .FileName = it.Code & ".png"}
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Dim path = LabelEngine.UniquePath(dlg.FileName)
            Using label = LabelRenderer.RenderLabel(it, 1400, 700)
                label.Save(path, Imaging.ImageFormat.Png)
            End Using
            SetStatus("保存しました: " & path)
        End Using
    End Sub

End Class
