Imports System.Data.OleDb
Public Class Dashback2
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
End Class