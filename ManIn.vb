Imports System.Data.OleDb
Imports System.Security.Cryptography
Imports System.Text
Public Class ManIn
    'Back-end Design---- Begins
    Dim da As New OleDbDataAdapter
    Dim dset As New DataSet
    Dim comm As OleDbCommand


    Function populate()
        da = New OleDbDataAdapter("Select * from Faculty", conn)
        dset = New DataSet
        da.Fill(dset, "Faculty")
        ' Encrypt the passcode column
        'EncryptPasscodeColumn(dset.Tables("Faculty"), "Passcode")
        DataGridView1.DataSource = dset.Tables("Faculty").DefaultView

        Return True
    End Function

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        da = New OleDbDataAdapter("Select * from Faculty where FacultyID like '" & txtSearch.Text & "%' or FullName like '" & txtSearch.Text & "%' or IDNum = '" & txtSearch.Text & "%'", conn)
        dset = New DataSet
        da.Fill(dset, "Faculty")
        'EncryptPasscodeColumn(dset.Tables("Faculty"), "Passcode")
        DataGridView1.DataSource = dset.Tables("Faculty").DefaultView
    End Sub
    Private Sub ManIn_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        populate()
        DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
        'For i As Integer = 0 To DataGridView1.Rows.Count - 1
        '    DataGridView1.Rows(i).Height = 100
        'Next
        For Each row As DataGridViewRow In DataGridView1.Rows
            row.Height = 100
        Next
        DataGridView1.Columns("IDNum").HeaderText = "ID Number"
        DataGridView1.Columns("FullName").HeaderText = "Full Name"
        DataGridView1.Columns("FacultyID").HeaderText = "Faculty ID"
        DataGridView1.Columns("Password").Visible = False
        Me.ActiveControl = Nothing
        Dim columnIndex As Integer = 0
        Dim newDisplayIndex As Integer = DataGridView1.Columns.Count - 1
        DataGridView1.Columns(columnIndex).DisplayIndex = newDisplayIndex
        pAdd1.Hide()
        pUpdate.Hide()
        btnAdd.Enabled = True
        txtSearch.Enabled = True
        DataGridView1.Enabled = True
    End Sub
    Private Sub pAdd1_Paint(sender As Object, e As PaintEventArgs) Handles pAdd1.Paint
        btnAdd.Enabled = False
        DataGridView1.Enabled = False
        txtSearch.Enabled = False
        pUpdate.Hide()
        Me.ActiveControl = Nothing
        txtPcode1.Text = "•"
    End Sub
    Private Sub pUpdate_Paint(sender As Object, e As PaintEventArgs) Handles pUpdate.Paint
        btnAdd.Enabled = False
        DataGridView1.Enabled = False
        txtSearch.Enabled = False
        pAdd1.Hide()
        Me.ActiveControl = Nothing
    End Sub
    Private Sub btnAdd_Click_1(sender As Object, e As EventArgs) Handles btnAdd.Click
        pAdd1.Show()
        btnAdd.Enabled = False
        DataGridView1.Enabled = False
        txtSearch.Enabled = False
        pUpdate.Hide()
        pUpdate.Hide()
    End Sub
    Private Sub btnAdd1_Click(sender As Object, e As EventArgs) Handles btnAdd1.Click
        If txtID1.Text = Nothing Or txtName1.Text = Nothing Or txtUname1.Text = Nothing Or txtPcode1.Text = Nothing Then
            txtID1.Clear()
            txtName1.Clear()
            txtUname1.Clear()
            txtPcode1.Clear()
            MsgBox("Sorry! Each field must have a value. Please try again.", MsgBoxStyle.Information)
        Else
            Conb()
            Dim comm As OleDbCommand
            comm = New OleDbCommand
            comm.Connection = conn
            comm.CommandText = "Insert into Faculty values('" & txtID1.Text & "', '" & txtName1.Text & "', '" & txtUname1.Text & "', '" & txtPcode1.Text & "')"
            comm.ExecuteNonQuery()
            populate()
            pAdd1.Hide()
            txtID1.Clear()
            txtName1.Clear()
            txtUname1.Clear()
            txtPcode1.Clear()
            btnAdd.Enabled = True
            DataGridView1.Enabled = True
            txtSearch.Enabled = True
            conn.Close()
            MsgBox("Added Successfully", MsgBoxStyle.Information)
        End If

    End Sub

    Private Sub btnCancel1_Click_1(sender As Object, e As EventArgs) Handles btnCancel1.Click
        pAdd1.Hide()
        txtID1.Clear()
        txtName1.Clear()
        txtPcode1.Clear()
        txtUname1.Clear()
        btnAdd.Enabled = True
        DataGridView1.Enabled = True
        txtSearch.Enabled = True
    End Sub
    Private Sub DataGridView1_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles DataGridView1.RowPostPaint

        Dim rowNumber As String = (e.RowIndex + 1).ToString()
        Dim rowHeaderBounds As New System.Drawing.Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y,
                                         DataGridView1.RowHeadersWidth - 4, e.RowBounds.Height)

        Dim textPosition As New System.Drawing.PointF(rowHeaderBounds.X + (rowHeaderBounds.Width - TextRenderer.MeasureText(rowNumber, DataGridView1.RowHeadersDefaultCellStyle.Font).Width) / 2,
                                   rowHeaderBounds.Y + (rowHeaderBounds.Height - TextRenderer.MeasureText(rowNumber, DataGridView1.RowHeadersDefaultCellStyle.Font).Height) / 2)

        e.Graphics.DrawString(rowNumber, DataGridView1.RowHeadersDefaultCellStyle.Font, SystemBrushes.ControlText, textPosition)

    End Sub
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

        Dim index As Integer
        index = e.RowIndex
        Dim selectedrow As DataGridViewRow
        selectedrow = DataGridView1.Rows(index)
        If e.ColumnIndex = 0 Then
            pUpdate.Show()
            If pAdd1.Visible Then
                pAdd1.Hide()
            End If
            btnAdd.Enabled = False
            DataGridView1.Enabled = False
            txtSearch.Enabled = False
            txtID2.Text = selectedrow.Cells(1).Value.ToString()
            txtName2.Text = selectedrow.Cells(2).Value.ToString()
            txtUname2.Text = selectedrow.Cells(3).Value.ToString()
        End If


    End Sub

    Dim command As String
    Dim myconn As OleDbConnection = New OleDbConnection
    Private Sub btnUp_Click(sender As Object, e As EventArgs) Handles btnUp.Click
        If txtID2.Text = Nothing Or txtName2.Text = Nothing Or txtUname2.Text = Nothing Then
            txtID2.Clear()
            txtName2.Clear()
            txtUname2.Clear()
            pUpdate.Hide()
            btnAdd.Enabled = True
            DataGridView1.Enabled = True
            txtSearch.Enabled = True
            MsgBox("Sorry! Each field must have a value. Please try again.", MsgBoxStyle.Information)
        Else
            Conb()
            command = "update Faculty set [FacultyID] = '" & txtID2.Text & "',[FullName] = '" & txtName2.Text & "', [IDNum] = '" & txtUname2.Text & "' where [FacultyID] = '" & txtID2.Text & "'"
            Dim cmd As OleDbCommand = New OleDbCommand(command, conn)
            MsgBox("Update Success")
            Try
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                myconn.Close()
                txtID2.Clear()
                txtName2.Clear()
                txtUname2.Clear()
                btnAdd.Enabled = True
                DataGridView1.Enabled = True
                txtSearch.Enabled = True
                pUpdate.Hide()
                populate()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If txtID2.Text = Nothing Or txtName2.Text = Nothing Or txtUname2.Text = Nothing Then
            txtID2.Clear()
            txtName2.Clear()
            txtUname2.Clear()
            MsgBox("Sorry! Each field must have a value. Please try again.", MsgBoxStyle.Information)
        Else
            Conb()
            command = "Delete * from Faculty where FacultyID = '" & txtID2.Text & "'"
            Dim cmd As OleDbCommand = New OleDbCommand(command, conn)
            Try
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                myconn.Close()
                txtID2.Clear()
                txtName2.Clear()
                txtUname2.Clear()
                btnAdd.Enabled = True
                DataGridView1.Enabled = True
                txtSearch.Enabled = True
                pUpdate.Hide()
                populate()
                conn.Close()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
    Private Sub btnCancel2_Click(sender As Object, e As EventArgs) Handles btnCancel2.Click
        pUpdate.Hide()
        txtName2.Clear()
        txtID2.Clear()
        txtUname2.Clear()
        btnAdd.Enabled = True
        DataGridView1.Enabled = True
        txtSearch.Enabled = True
    End Sub

    Private Sub ManIn_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        pAdd1.Hide()
        txtID1.Clear()
        txtName1.Clear()
        txtPcode1.Clear()
        txtUname1.Clear()
        pUpdate.Hide()
        txtSearch.Clear()
        txtName2.Clear()
        txtID2.Clear()
        txtUname2.Clear()
        btnAdd.Enabled = True
        DataGridView1.Enabled = True
        txtSearch.Enabled = True
    End Sub


End Class
'DataGridView1.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
'DataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkSlateGray

'DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray
'DataGridView1.EnableHeadersVisualStyles = False
'DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
'DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
'DataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True

'Private Function ComputeSHA256Hash(ByVal input As String) As String
'    Using sha256 As SHA256 = SHA256.Create()
'        Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(input))
'        Dim builder As New StringBuilder()

'        For i As Integer = 0 To bytes.Length - 1
'            builder.Append(bytes(i).ToString("x2"))
'        Next
'        Return builder.ToString()
'    End Using
'End Function

'Private Function GenerateSalt(ByVal length As Integer) As String
'    Dim rng As New RNGCryptoServiceProvider()
'    Dim saltBytes(length - 1) As Byte
'    rng.GetBytes(saltBytes)
'    Return Convert.ToBase64String(saltBytes)
'End Function


'Private Function EncryptPasscode(ByVal passcode As String) As String
'    Dim salt As String = GenerateSalt(16) ' Generate a random salt
'    Dim hashedPasscode As String = ComputeSHA256Hash(passcode + salt) ' Hash passcode + salt
'    ' Truncate the hash to 20 characters
'    Dim truncatedHash As String = hashedPasscode.Substring(0, Math.Min(hashedPasscode.Length, 20))
'    Return truncatedHash
'End Function
'Private Sub EncryptPasscodeColumn(ByVal dataTable As DataTable, ByVal columnName As String)
'    ' Get the index of the passcode column
'    Dim passcodeColumnIndex As Integer = dataTable.Columns(columnName).Ordinal

'    ' Encrypt passcodes for each row in the DataTable
'    For Each row As DataRow In dataTable.Rows
'        Dim passcode As String = row(passcodeColumnIndex).ToString()
'        Dim encryptedPasscode As String = EncryptPasscode(passcode)
'        row(passcodeColumnIndex) = encryptedPasscode
'    Next
'End Sub
'Dim comm1 As New OleDbCommand
'comm1.Connection = conn
'comm1.CommandText = "Delete * from Attendance where [FacultyID] = '" & facid & "'"
'comm1.ExecuteNonQuery()

'Dim comm2 As New OleDbCommand
'comm2.Connection = conn
'comm2.CommandText = "Delete * from Attendeds where [FacultyID] = '" & facid & "'"
'comm2.ExecuteNonQuery()

'Dim comm3 As New OleDbCommand
'comm3.Connection = conn
'comm3.CommandText = "Delete * from Headers2 where [FacultyID] = '" & facid & "'"
'comm3.ExecuteNonQuery()

'Dim comm4 As OleDbCommand
'comm4 = New OleDbCommand
'comm4.Connection = conn
'comm4.CommandText = "Delete * from Faculty where [FacultyID] = '" & facid & "'"
'comm4.ExecuteNonQuery()
'conn.Close()