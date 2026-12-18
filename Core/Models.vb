
Imports System

' ラベル1件分のデータ。無料版・有料版で共通の保存形式(JSON)。
Public Class LabelItem
Public Property Id As String = Guid.NewGuid().ToString("N")
Public Property Code As String = ""
Public Property Title As String = ""
Public Property Category As String = ""
Public Property Detail As String = ""
Public Property Note As String = ""
Public Property Flag As Boolean = False
Public Property CreatedAt As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")

Public Function CloneItem() As LabelItem
Return New LabelItem With {
.Id = Id,.Code = Code,.Title = Title,.Category = Category,
.Detail = Detail,.Note = Note,.Flag = Flag,.CreatedAt = CreatedAt}
End Function

Public Function Summary() As String
Dim flagText = If(Flag, " [" & ProductInfo.FlagLabel & "]", "")
Return Code & " " & Title & flagText & vbLf &
ProductInfo.CategoryLabel & ": " & Category & vbLf &
ProductInfo.DetailLabel & ": " & Detail &
If(String.IsNullOrWhiteSpace(Note), "", vbLf & ProductInfo.NoteLabel & ": " & Note)
End Function
End Class
