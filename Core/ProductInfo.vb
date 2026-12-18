Imports System.Collections.Generic

' 製品固有の表示名・項目名・デモデータ(ダミーのみ)。
Public Module ProductInfo
    Public Const AppTitle As String = "ネジ袋ラベル工房"
    Public Const Tagline As String = "分解した家具のネジ袋にQRラベル。組み立てる時に迷子になりません"
    Public Const CodePrefix As String = "PART"
    Public Const TitleLabel As String = "家具・部位"
    Public Const CategoryLabel As String = "家具名"
    Public Const DetailLabel As String = "ネジ・パーツ内容"
    Public Const NoteLabel As String = "組み立てメモ"
    Public Const FlagLabel As String = "小さいパーツ・不足注意"

    Public ReadOnly CategorySuggestions As List(Of String) = New List(Of String) From {"本棚", "ベッド", "机", "カラーボックス", "テレビ台", "食器棚"}

    Public Function DemoItems() As List(Of LabelItem)
        Return New List(Of LabelItem) From {
            New LabelItem With {.Code = "PART-001", .Title = "本棚 側板", .Category = "本棚", .Detail = "木ネジ×8、ダボ×4", .Note = "先に側板と天板を固定", .Flag = False},
            New LabelItem With {.Code = "PART-002", .Title = "ベッド フレーム", .Category = "ベッド", .Detail = "ボルト×12、ワッシャー×12", .Note = "六角レンチが必要", .Flag = True},
            New LabelItem With {.Code = "PART-003", .Title = "机 脚部", .Category = "机", .Detail = "ネジ×16", .Note = "", .Flag = False},
            New LabelItem With {.Code = "PART-004", .Title = "カラーボックス 背板", .Category = "カラーボックス", .Detail = "釘×20", .Note = "小さいので袋を二重に", .Flag = True}
        }
    End Function
End Module
