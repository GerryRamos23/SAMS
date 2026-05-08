Imports System.Data.OleDb
Public Class Accset2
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
    Sub childform(ByVal panel As Form)
        PanelAll.Controls.Clear()
        panel.TopLevel = False
        panel.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        panel.Dock = DockStyle.Fill
        PanelAll.Controls.Add(panel)
        panel.Show()
    End Sub
    Private Sub Accset2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim upPas2 As New UpPas2(facID)
        childform(upPas2)
    End Sub
    'Private Sub Acc_Click_1(sender As Object, e As EventArgs) Handles btnAcc.Click
    '    Dim upAcc2 As New UpAcc2(facID)
    '    childform(upAcc2)
    'End Sub
    'Private Sub Pass_Click_1(sender As Object, e As EventArgs) Handles btnPass.Click
    '    Dim upPas2 As New UpPas2(facID)
    '    childform(upPas2)
    'End Sub
End Class