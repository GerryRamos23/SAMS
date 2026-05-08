Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports System.Data.OleDb

Public Class AdDash
    Private ReadOnly adminID As String
    Private ReadOnly names As String

    ' Constructor to accept FacultyID parameter
    Public Sub New(ByVal adminID1 As String, ByVal Name1 As String)
        InitializeComponent()
        Me.adminID = adminID1
        Me.names = Name1
    End Sub

    ' Accessor method to get FacultyID
    Public Function GetAdminID() As String
        Return adminID
    End Function
    Public Function GetName() As String
        Return names
    End Function
    Sub childform(ByVal panel As Form)
        PanelAll.Controls.Clear()
        panel.TopLevel = False
        panel.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        panel.Dock = DockStyle.Fill
        PanelAll.Controls.Add(panel)
        panel.Show()
    End Sub
    Private Sub AdDash_Load(sender As Object, e As EventArgs) Handles Me.Load
        lblAdName.Text = names
        pChange.Hide()
        txtRNP.PasswordChar = "•"
        txtOP.PasswordChar = "•"
        txtNP.PasswordChar = "•"
        pChangepass.Hide()
    End Sub
    Private Sub dashB_Click(sender As Object, e As EventArgs) Handles btnHome.Click
        childform(DashBack)
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub btnInstruck_Click(sender As Object, e As EventArgs) Handles btnInstruct.Click
        childform(ManIn)
        pChange.Hide()
        pChangepass.Hide()
    End Sub


    Private Sub btnStudent_Click(sender As Object, e As EventArgs) Handles btnStudent.Click
        childform(StudentsAll)
        pChange.Hide()
        pChangepass.Hide()
    End Sub
    Private Sub btnSetting_Click(sender As Object, e As EventArgs) Handles btnSetting.Click

        If pChange.Visible = True Or pChangepass.Visible = True Then
            pChange.Visible = False
            pChangepass.Visible = False
        ElseIf pChange.Visible = False Or pChangepass.Visible = False Then
            pChange.Visible = True

        End If
    End Sub
    Private Sub Panel2_Click(sender As Object, e As EventArgs) Handles Panel2.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.Close()
        Login.Show()
        pChangepass.Hide()
        pChange.Hide()
    End Sub

    Private Sub btnChangepass_Click(sender As Object, e As EventArgs) Handles btnChangepass.Click
        pChangepass.Show()
        pChange.Hide()
    End Sub
    Dim pro As String
    Dim connstring As String
    Dim command As String
    Dim myconn As OleDbConnection = New OleDbConnection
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
            command = "update Main set [Password] = '" & txtNP.Text & "' where [Password] = '" & txtOP.Text & "' and [AdminID] = '" & adminID & "'"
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
    Private Sub PanelAll_Click(sender As Object, e As EventArgs) Handles PanelAll.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub pChangepass_Paint(sender As Object, e As PaintEventArgs) Handles pChangepass.Paint
        pChange.Hide()
    End Sub

    Private Sub Panel3_Click(sender As Object, e As EventArgs) Handles Panel3.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        pChangepass.Show()
    End Sub

    Private Sub AdDash_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub lblAdName_Click(sender As Object, e As EventArgs) Handles lblAdName.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub

    Private Sub AccS1_Click(sender As Object, e As EventArgs) Handles AccS1.Click
        pChange.Hide()
        pChangepass.Hide()
    End Sub
End Class