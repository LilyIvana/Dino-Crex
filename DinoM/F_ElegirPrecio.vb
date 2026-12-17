
Imports Logica.AccesoLogica
Imports Janus.Windows.GridEX
Imports DevComponents.DotNetBar
Imports System.IO
Imports DevComponents.DotNetBar.SuperGrid

Public Class F_ElegirPrecio
    Public Codigo As String = ""
    Public Aceptar As Boolean = False


    Private Sub btnPrecioA_Click(sender As Object, e As EventArgs) Handles btnPrecioA.Click
        Aceptar = False
        Me.Close()
    End Sub

    Private Sub HabilitarEnter(sender As Object, e As KeyPressEventArgs)
        If (e.KeyChar = ChrW(Keys.Enter)) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub


    Private Sub btnDescuento_Click(sender As Object, e As EventArgs) Handles btnDescuento.Click
        Aceptar = True
        Me.Close()
    End Sub
End Class