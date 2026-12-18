
Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Text.RegularExpressions

' 検証・採番・検索・QRペイロード・レイアウト計算などのロジック(UI分離)。
Public Module LabelEngine

Public Function Validate(item As LabelItem, existing As List(Of LabelItem)) As List(Of String)
Dim errors As New List(Of String)()
If item Is Nothing Then
errors.Add("データがありません")
Return errors
End If
If String.IsNullOrWhiteSpace(item.Code) Then errors.Add("番号を入力してください")
If Not String.IsNullOrWhiteSpace(item.Code) AndAlso
Not Regex.IsMatch(item.Code.Trim(), "^[A-Za-z0-9][A-Za-z0-9\-]*$") Then
errors.Add("番号は英数字とハイフンで入力してください")
End If
If String.IsNullOrWhiteSpace(item.Title) Then
errors.Add(ProductInfo.TitleLabel & "を入力してください")
End If
If existing IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(item.Code) Then
Dim dup = existing.Any(Function(x) x.Id <> item.Id AndAlso
String.Equals(x.Code.Trim(), item.Code.Trim(), StringComparison.OrdinalIgnoreCase))
If dup Then errors.Add("番号 " & item.Code.Trim() & " は既に使われています")
End If
Return errors
End Function

' 既存番号の最大値+1で次の番号を作る(例: BOX-004)。
Public Function NextCode(existing As List(Of LabelItem), prefix As String) As String
Dim maxNo As Integer = 0
If existing IsNot Nothing Then
For Each x In existing
Dim m = Regex.Match(If(x.Code, ""), "^" & Regex.Escape(prefix) & "-(\d+)$",
RegexOptions.IgnoreCase)
If m.Success Then
Dim n As Integer
If Integer.TryParse(m.Groups(1).Value, n) AndAlso n > maxNo Then maxNo = n
End If
Next
End If
Return prefix & "-" & (maxNo + 1).ToString("000")
End Function

Public Function Search(items As List(Of LabelItem), keyword As String) As List(Of LabelItem)
If items Is Nothing Then Return New List(Of LabelItem)()
Dim sorted = items.OrderBy(Function(x) x.Code, StringComparer.OrdinalIgnoreCase).ToList()
If String.IsNullOrWhiteSpace(keyword) Then Return sorted
Dim k = keyword.Trim()
Return sorted.Where(Function(x) _
(If(x.Code, "") & " " & If(x.Title, "") & " " & If(x.Category, "") & " " &
If(x.Detail, "") & " " & If(x.Note, "")).IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0).ToList()
End Function

' QRコードに入れるテキスト。スマホで読むだけで中身が分かる形式。
Public Function BuildPayload(item As LabelItem) As String
Dim lines As New List(Of String)()
lines.Add("")
lines.Add("番号: " & item.Code)
lines.Add(ProductInfo.TitleLabel & ": " & item.Title)
If Not String.IsNullOrWhiteSpace(item.Category) Then
lines.Add(ProductInfo.CategoryLabel & ": " & item.Category)
End If
If Not String.IsNullOrWhiteSpace(item.Detail) Then
lines.Add(ProductInfo.DetailLabel & ": " & item.Detail)
End If
If Not String.IsNullOrWhiteSpace(item.Note) Then
lines.Add(ProductInfo.NoteLabel & ": " & item.Note)
End If
If item.Flag Then lines.Add(ProductInfo.FlagLabel & ": あり")
Return String.Join(vbLf, lines)
End Function

' BuildPayloadの逆変換(検証・取り込み用)。
Public Function ParsePayload(text As String) As LabelItem
Dim item As New LabelItem()
If String.IsNullOrWhiteSpace(text) Then Return item
For Each raw In text.Replace(vbCrLf, vbLf).Split({vbLf}, StringSplitOptions.None)
Dim line = raw.Trim()
Dim idx = line.IndexOf(": ")
If idx <= 0 Then Continue For
Dim key = line.Substring(0, idx)
Dim val = line.Substring(idx + 2)
Select Case key
Case "番号": item.Code = val
Case ProductInfo.TitleLabel: item.Title = val
Case ProductInfo.CategoryLabel: item.Category = val
Case ProductInfo.DetailLabel: item.Detail = val
Case ProductInfo.NoteLabel: item.Note = val
Case ProductInfo.FlagLabel: item.Flag = (val = "あり")
End Select
Next
Return item
End Function

' シート面付けのセル矩形を計算する(重なりなし)。
Public Function ComputeCells(pageW As Single, pageH As Single, cols As Integer, rows As Integer,
margin As Single, gap As Single) As List(Of RectangleF)
Dim cells As New List(Of RectangleF)()
If cols <= 0 OrElse rows <= 0 Then Return cells
Dim cellW = (pageW - margin * 2 - gap * (cols - 1)) / cols
Dim cellH = (pageH - margin * 2 - gap * (rows - 1)) / rows
If cellW <= 0 OrElse cellH <= 0 Then Return cells
For r = 0 To rows - 1
For c = 0 To cols - 1
cells.Add(New RectangleF(margin + c * (cellW + gap),
margin + r * (cellH + gap), cellW, cellH))
Next
Next
Return cells
End Function

' 既存ファイルを上書きしない一意なパスを返す(同名があれば連番を付ける)。
Public Function UniquePath(path As String) As String
If Not File.Exists(path) Then Return path
Dim dir = IO.Path.GetDirectoryName(path)
Dim name = IO.Path.GetFileNameWithoutExtension(path)
Dim ext = IO.Path.GetExtension(path)
For i = 2 To 9999
Dim candidate = IO.Path.Combine(dir, name & "-" & i.ToString() & ext)
If Not File.Exists(candidate) Then Return candidate
Next
Return IO.Path.Combine(dir, name & "-" & Guid.NewGuid().ToString("N").Substring(0, 8) & ext)
End Function
End Module
