Imports System.Data.OleDb
Module Database1

    Public ConnStr As String = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source=" & Application.StartupPath & "\sams.accdb"
    Public conn As New OleDbConnection(ConnStr)
    Function Conb()

        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
        Return True
    End Function

End Module

