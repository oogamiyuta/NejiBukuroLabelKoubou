
Imports System
Imports System.Collections.Generic
Imports System.Drawing

' ラベル1枚とシート全体の描画(印刷・画像保存・プレビュー共通)。
Public Module LabelRenderer

Public Function RenderLabel(item As LabelItem, width As Integer, height As Integer) As Bitmap
Dim bmp As New Bitmap(Math.Max(50, width), Math.Max(50, height))
Using g = Graphics.FromImage(bmp)
g.Clear(Color.White)
g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias
Using pen As New Pen(Color.FromArgb(60, 60, 60), 3)
g.DrawRectangle(pen, 2, 2, bmp.Width - 5, bmp.Height - 5)
End Using
Dim qrSize = Math.Min(bmp.Height - 24, CInt(bmp.Width * 0.34))
Using qr = QrRenderer.CreateBitmap(LabelEngine.BuildPayload(item), 8)
g.DrawImage(qr, bmp.Width - qrSize - 12, 12, qrSize, qrSize)
End Using
Dim textW = bmp.Width - qrSize - 36
Dim y As Single = 14
Using fCode As New Font("Yu Gothic UI", Math.Max(14, bmp.Height * 0.11F), FontStyle.Bold)
g.DrawString(item.Code, fCode, Brushes.Black, 16, y)
y += fCode.Height + 4
End Using
Using fTitle As New Font("Yu Gothic UI", Math.Max(13, bmp.Height * 0.1F), FontStyle.Bold)
Dim rect As New RectangleF(16, y, textW, fTitle.Height * 2.2F)
g.DrawString(item.Title, fTitle, Brushes.Black, rect)
y += fTitle.Height * 2.2F
End Using
Using fBody As New Font("Yu Gothic UI", Math.Max(11, bmp.Height * 0.075F))
Dim body = ProductInfo.CategoryLabel & ": " & item.Category & vbLf &
ProductInfo.DetailLabel & ": " & item.Detail &
If(String.IsNullOrWhiteSpace(item.Note), "",
vbLf & ProductInfo.NoteLabel & ": " & item.Note)
Dim rect As New RectangleF(16, y, textW, bmp.Height - y - 40)
g.DrawString(body, fBody, Brushes.Black, rect)
End Using
If item.Flag Then
Using fFlag As New Font("Yu Gothic UI", Math.Max(12, bmp.Height * 0.09F), FontStyle.Bold)
Dim label = "★ " & ProductInfo.FlagLabel
Dim size = g.MeasureString(label, fFlag)
Dim rect As New RectangleF(16, bmp.Height - size.Height - 14,
size.Width + 20, size.Height + 8)
Using brush As New SolidBrush(Color.FromArgb(200, 30, 30))
g.FillRectangle(brush, rect)
End Using
g.DrawString(label, fFlag, Brushes.White, rect.X + 10, rect.Y + 4)
End Using
End If
End Using
Return bmp
End Function

' A4相当(2480x3508px、300dpi)に2列x4段で面付けしたシート画像。
Public Function RenderSheet(items As List(Of LabelItem), cols As Integer, rows As Integer) As Bitmap
Dim pageW = 2480, pageH = 3508
Dim bmp As New Bitmap(pageW, pageH)
Using g = Graphics.FromImage(bmp)
g.Clear(Color.White)
Dim cells = LabelEngine.ComputeCells(pageW, pageH, cols, rows, 90, 40)
For i = 0 To Math.Min(items.Count, cells.Count) - 1
Dim cell = cells(i)
Using label = RenderLabel(items(i), CInt(cell.Width), CInt(cell.Height))
g.DrawImage(label, cell.X, cell.Y, cell.Width, cell.Height)
End Using
Next
End Using
Return bmp
End Function
End Module
