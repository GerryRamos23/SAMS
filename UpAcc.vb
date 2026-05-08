Imports System.Data.OleDb
Public Class UpAcc

    Dim pro As String
    Dim connstring As String
    Dim command As String
    Dim myconn As OleDbConnection = New OleDbConnection


    Private Sub Save_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtID.Text = Nothing Xor txtName.Text = Nothing Then
            txtID.Clear()
            txtName.Clear()
            MsgBox("Sorry! Each field must have a value. Plese try again.", MsgBoxStyle.Exclamation)
        Else
            pro = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user1\source\repos\SAMS\bin\x64\Debug\sams.accdb"
            connstring = pro
            myconn.ConnectionString = connstring
            myconn.Open()
            command = "update Main set [Name] = '" & txtName.Text & "' where [AdminID] = '" & txtID.Text & "'"
            Dim cmd As OleDbCommand = New OleDbCommand(command, myconn)
            MsgBox("Update Success")
            Try
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                myconn.Close()
                txtID.Clear()
                txtName.Clear()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If

    End Sub

    Private Sub UpAcc_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        txtID.Clear()
        txtName.Clear()
    End Sub
End Class