Imports System.Data.OleDb
Public Class UpPas2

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
    Private Sub UpPas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtNP.PasswordChar = "*"
        txtOP.PasswordChar = "*"
        txtRNP.PasswordChar = "*"
    End Sub
    Dim pro As String
    Dim connstring As String
    Dim command As String
    Dim myconn As OleDbConnection = New OleDbConnection
    Private Sub Save_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtRNP.Text = Nothing Xor txtNP.Text = Nothing Xor txtOP.Text = Nothing Then
            txtNP.Clear()
            txtRNP.Clear()
            txtOP.Clear()
            MsgBox("Sorry! Each field must have a value. Plese try again.", MsgBoxStyle.Exclamation)
        Else
            Conb()
            Dim oldPasscode As String = txtOP.Text
            Dim newPasscode As String = txtNP.Text
            Dim repeatPasscode As String = txtRNP.Text
            If newPasscode = repeatPasscode Then
                command = "update Faculty set [Passcode] = '" & newPasscode & "' where [Passcode] = '" & oldPasscode & "' and [FacultyID] = '" & facID & "'"
                Dim cmd As OleDbCommand = New OleDbCommand(command, conn)
                MsgBox("Update Success")
                Try
                    cmd.ExecuteNonQuery()
                    cmd.Dispose()
                    conn.Close()
                    txtOP.Clear()
                    txtNP.Clear()
                    txtRNP.Clear()
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            Else
                MsgBox("Your New Passcode and Repeat Passcode must be same")
            End If
        End If
        ' Retrieve the repeated password from the user

        ' Check if the new password and repeated password match
        'If newPassword = repeatPassword Then
        '    Dim updateQuery As String = "UPDATE Users SET Password = @NewPassword WHERE UserID = @UserID AND Password = @OldPassword"

        '    Using connection As New OleDbConnection(connectionString)
        '        Using command As New OleDbCommand(updateQuery, connection)
        '            ' Add parameters to the command
        '            command.Parameters.AddWithValue("@NewPassword", newPassword)
        '            command.Parameters.AddWithValue("@UserID", userID)
        '            command.Parameters.AddWithValue("@OldPassword", oldPassword)

        '            connection.Open()
        '            ' Execute the command
        '            Dim rowsAffected As Integer = command.ExecuteNonQuery()

        '            If rowsAffected > 0 Then
        '                MessageBox.Show("Password updated successfully.")
        '            Else
        '                MessageBox.Show("Failed to update password. Please check your old password.")
        '            End If
        '        End Using
        '    End Using
        'Else
        '    MessageBox.Show("New password and repeated password do not match. Please try again.")
        'End If
    End Sub

    Private Sub UpPas2_Leave(sender As Object, e As EventArgs) Handles Me.Leave

        txtOP.Clear()
        txtNP.Clear()
        txtRNP.Clear()
    End Sub
End Class