
Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Text.Json

' ラベルデータのJSON保存(%AppData%配下、無料版・有料版共通)。外部送信なし。
Public Module LabelStore

Public Function DefaultPath() As String
Return Path.Combine(
Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
Edition.DataFolderName, "labels.json")
End Function

Public Function Load(path As String) As List(Of LabelItem)
If Not File.Exists(path) Then Return New List(Of LabelItem)()
Try
Dim json = File.ReadAllText(path)
Dim items = JsonSerializer.Deserialize(Of List(Of LabelItem))(json)
Return If(items, New List(Of LabelItem)())
Catch
' 壊れたファイルは上書きせず、空として起動する(元ファイルは残る)。
Return New List(Of LabelItem)()
End Try
End Function

Public Sub Save(path As String, items As List(Of LabelItem))
Dim dir = IO.Path.GetDirectoryName(path)
If Not String.IsNullOrEmpty(dir) Then Directory.CreateDirectory(dir)
Dim json = JsonSerializer.Serialize(items,
New JsonSerializerOptions With {.WriteIndented = True})
Dim tmp = path & ".tmp"
File.WriteAllText(tmp, json, New Text.UTF8Encoding(False))
If File.Exists(path) Then
File.Replace(tmp, path, Nothing)
Else
File.Move(tmp, path)
End If
End Sub

Public Function ToJson(items As List(Of LabelItem)) As String
Return JsonSerializer.Serialize(items,
New JsonSerializerOptions With {.WriteIndented = True})
End Function

Public Function FromJson(json As String) As List(Of LabelItem)
If String.IsNullOrWhiteSpace(json) Then Return New List(Of LabelItem)()
Dim items = JsonSerializer.Deserialize(Of List(Of LabelItem))(json)
Return If(items, New List(Of LabelItem)())
End Function
End Module
