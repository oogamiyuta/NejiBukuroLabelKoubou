
Imports System
Imports System.Drawing
Imports System.IO
Imports QRCoder

' QRコード生成。QRCoder(MITライセンス、商用販売可)を使用。判断はTHIRD-PARTY-NOTICES.md。
Public Module QrRenderer

Public Function CreateBitmap(text As String, pixelsPerModule As Integer) As Bitmap
If String.IsNullOrEmpty(text) Then text = " "
Using gen As New QRCodeGenerator()
Using data = gen.CreateQrCode(text, QRCodeGenerator.ECCLevel.M)
Using qr As New QRCode(data)
Return qr.GetGraphic(Math.Max(1, pixelsPerModule), Color.Black, Color.White, True)
End Using
End Using
End Using
End Function

Public Function CreatePngBytes(text As String, pixelsPerModule As Integer) As Byte()
Using bmp = CreateBitmap(text, pixelsPerModule)
Using ms As New MemoryStream()
bmp.Save(ms, Imaging.ImageFormat.Png)
Return ms.ToArray()
End Using
End Using
End Function
End Module
