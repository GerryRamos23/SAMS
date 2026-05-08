Imports System.Data.OleDb
Public Class UpAcc2

    Private ReadOnly facID As String

    ' Constructor to accept FacultyID parameter
    Public Sub New(ByVal facultyID As String)
        InitializeComponent()
        Me.facID = facultyID
    End Sub

    ' Accessor method to get FacultyID
    Public Function GetFacultyID() As String
        Return facID
    End Function
    Dim pro As String
    Dim connstring As String
    Dim command As String
    Dim myconn As OleDbConnection = New OleDbConnection

    Private Sub Save_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtName.Text = Nothing Xor txtID.Text = Nothing Then
            txtID.Clear()
            txtName.Clear()
            MsgBox("Sorry! Each field must have a value. Plese try again.", MsgBoxStyle.Exclamation)
        Else
            pro = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user1\source\repos\SAMS\bin\x64\Debug\sams.accdb"
            connstring = pro
            myconn.ConnectionString = connstring
            myconn.Open()
            command = "update Faculty set [FacultyID] = '" & txtID.Text & "', [Name] = '" & txtName.Text & "' where [FacultyID] = '" & facID & "'"
            Dim cmd As OleDbCommand = New OleDbCommand(command, myconn)
            MsgBox("Update Success")
            Try
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                conn.Close()
                txtID.Clear()
                txtName.Clear()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If

    End Sub

    Private Sub UpAcc2_Leave(sender As Object, e As EventArgs) Handles Me.Leave

        txtID.Clear()
        txtName.Clear()
    End Sub
End Class


