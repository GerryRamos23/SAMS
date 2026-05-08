Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports System.Data.OleDb
Public Class InsDash
    Private ReadOnly facID As String
    Private ReadOnly names As String
    ' Constructor to accept FacultyID parameter
    Public Sub New(ByVal facultyID As String, ByVal Names1 As String)
        InitializeComponent()
        Me.facID = facultyID
        Me.names = Names1
    End Sub

    ' Accessor method to get FacultyID
    Public Function GetFacultyID() As String
        Return facID
    End Function
    Public Function GetNames1() As String
        Return names
    End Function

    Private Sub InsDash_Load(sender As Object, e As EventArgs) Handles Me.Load
        lblName.Text = names
        pChange.Hide()
        txtRNP.PasswordChar = "•"
        txtOP.PasswordChar = "•"
        txtNP.PasswordChar = "•"
        pChangepass.Hide()
    End Sub
    Sub childform(ByVal panel As Form)
        PanelAll.Controls.Clear()
        panel.TopLevel = False
        panel.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        panel.Dock = DockStyle.Fill
        PanelAll.Controls.Add(panel)
        panel.Show()
    End Sub
    Private Sub dashB_Click(sender As Object, e As EventArgs) Handles btnDashB.Click
        Dim db2 As New Dashback2(facID)
        childform(db2)
        pChange.Hide()
        pChangepass.Hide()
    End Sub
    Private Sub btnQRScan_Click(sender As Object, e As EventArgs) Handles btnQRScan.Click
        Dim forms2 As New Form2(facID)
        childform(forms2)
        pChange.Hide()
        pChangepass.Hide()
    End Sub
    Private Sub btnClass_Click(sender As Object, e As EventArgs) Handles btnClass.Click
        Dim msub As New MySub(facID, names)
        childform(msub)
        pChange.Hide()
        pChangepass.Hide()
    End Sub
    'Private Sub btnStud_Click(sender As Object, e As EventArgs) Handles btnStud.Click
    '    childform(StudentsAll)
    'End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.Close()
        Login.Show()
        pChangepass.Hide()
        pChange.Hide()
    End Sub

    Private Sub btnSetting_Click(sender As Object, e As EventArgs) Handles btnSetting.Click
        If pChange.Visible = True Or pChangepass.Visible = True Then
            pChange.Visible = False
            pChangepass.Visible = False
        ElseIf pChange.Visible = False Or pChangepass.Visible = False Then
            pChange.Visible = True

        End If
    End Sub

    Private Sub InsDash_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub InsDash_Click(sender As Object, e As EventArgs) Handles Me.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub



    Private Sub Panel7_Click(sender As Object, e As EventArgs) Handles Panel7.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub AccS2_Click(sender As Object, e As EventArgs) Handles AccS2.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub lblName_Click(sender As Object, e As EventArgs) Handles lblName.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub PanelAll_Click(sender As Object, e As EventArgs) Handles PanelAll.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Dim pro As String
    Dim connstring As String
    Dim command As String
    Dim myconn As OleDbConnection = New OleDbConnection

    Private Sub btnChangepass_Click(sender As Object, e As EventArgs) Handles btnChangepass.Click
        pChangepass.Show()
        pChange.Hide()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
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
            command = "update Faculty set [Password] = '" & txtNP.Text & "' where [Password] = '" & txtOP.Text & "' And [FacultyID] = '" & facID & "'"
            Dim cmd As OleDbCommand = New OleDbCommand(command, myconn)
            MsgBox("Update Success")
            Try
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                myconn.Close()
                txtOP.Clear()
                txtNP.Clear()
                txtRNP.Clear()
                pChange.Hide()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
End Class


