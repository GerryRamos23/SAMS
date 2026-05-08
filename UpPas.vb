Imports System.Data.OleDb
Public Class UpPas

    Dim pro As String
    Dim connstring As String
    Dim command As String
    Dim myconn As OleDbConnection = New OleDbConnection
    Private Sub Save_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtNP.Text = Nothing Xor txtOP.Text = Nothing Xor txtRNP.Text = Nothing Then
            txtNP.Clear()
            txtOP.Clear()
            txtRNP.Clear()
            MsgBox("Sorry! Each field must have a value. Plese try again.", MsgBoxStyle.Exclamation)
        Else
            pro = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user1\source\repos\SAMS\bin\x64\Debug\sams.accdb"
            connstring = pro
            myconn.ConnectionString = connstring
            myconn.Open()
            command = "update Main set [Passcode] = '" & txtNP.Text & "' where [Passcode] = '" & txtOP.Text & "'"
            Dim cmd As OleDbCommand = New OleDbCommand(command, myconn)
            MsgBox("Update Success")
            Try
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                myconn.Close()
                txtOP.Clear()
                txtNP.Clear()
                txtRNP.Clear()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If

    End Sub

    Private Sub UpPas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtRNP.PasswordChar = "*"
        txtOP.PasswordChar = "*"
        txtNP.PasswordChar = "*"
    End Sub

    Private Sub UpPas_Leave(sender As Object, e As EventArgs) Handles Me.Leave

        txtOP.Clear()
        txtNP.Clear()
        txtRNP.Clear()
    End Sub
End Class