Imports System.Data.OleDb
Imports System.Windows.Forms.VisualStyles

Public Class MySub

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
    Public Function GetNmes1() As String
        Return names
    End Function
    Function populate3()
        Dim scheduleQuery As String = "SELECT * FROM Schedule WHERE FacultyID = '" & facID & "'"
        Dim scheduleDataAdapter As New OleDbDataAdapter(scheduleQuery, conn)
        Dim scheduleDataSet As New DataSet()
        scheduleDataAdapter.Fill(scheduleDataSet, "Schedule")
        DataGridView3.DataSource = scheduleDataSet.Tables("Schedule").DefaultView
        Return True
    End Function

    Private Sub MySub_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridView3.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
        For Each row As DataGridViewRow In DataGridView3.Rows
            row.Height = 100
        Next
        populate3()
        pAdd1.Hide()
        pUp2.Hide()
        btnAdd.Enabled = True
        DataGridView3.Enabled = True
    End Sub


    Private Sub pAdd21_Paint(sender As Object, e As PaintEventArgs) Handles pAdd1.Paint
        cbSection1.DropDownStyle = ComboBoxStyle.DropDownList
        cbYear1.DropDownStyle = ComboBoxStyle.DropDownList
        cbSubname1.DropDownStyle = ComboBoxStyle.DropDownList
        btnAdd.Enabled = False
        DataGridView3.Enabled = False


        Using connection As New OleDbConnection(ConnStr)
            connection.Open()

            Dim query As String = "select SubName from Subjects"
            Using command As New OleDbCommand(query, connection)
                Dim adapter As New OleDbDataAdapter(command)

                Dim talble As New DataTable()
                adapter.Fill(talble)
                cbSubname1.DataSource = talble
                cbSubname1.DisplayMember = "SubName"
            End Using
        End Using
    End Sub

    Private Sub cbSection1_TextUpdate(sender As Object, e As EventArgs) Handles cbSection1.TextUpdate
        If cbSection1.FindString(cbSection1.Text) < 0 Then
            cbSection1.Text = ""
        End If
    End Sub

    Private Sub cbYear1_TextUpdate(sender As Object, e As EventArgs) Handles cbYear1.TextUpdate
        If cbYear1.FindString(cbYear1.Text) < 0 Then
            cbYear1.Text = ""
        End If
    End Sub
    Private Sub cbSection2_TextUpdate(sender As Object, e As EventArgs) Handles cbSection2.TextUpdate
        If cbSection2.FindString(cbSection2.Text) < 0 Then
            cbSection2.Text = ""
        End If
    End Sub

    Private Sub cbYear2_TextUpdate(sender As Object, e As EventArgs) Handles cbYear2.TextUpdate
        If cbYear2.FindString(cbYear2.Text) < 0 Then
            cbYear2.Text = ""
        End If
    End Sub

    Private Sub pUp2_Paint(sender As Object, e As PaintEventArgs) Handles pUp2.Paint
        cbSection2.DropDownStyle = ComboBoxStyle.DropDownList
        cbYear2.DropDownStyle = ComboBoxStyle.DropDownList
        btnAdd.Enabled = False
        DataGridView3.Enabled = False
        cbSubname2.Enabled = False
        cbYear2.Enabled = False
        cbSection2.Enabled = False
        pAdd1.Hide()

    End Sub
    Private Sub btnAdd2_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        pAdd1.Show()
        DataGridView3.Enabled = False
        btnAdd.Enabled = False
        pUp2.Hide()
    End Sub

    Private Sub btnAdd21_Click(sender As Object, e As EventArgs) Handles btnAdd1.Click
        If cbSubname1.Text = "" Or txtDay1.Text = Nothing Or txtTime1.Text = Nothing Or cbYear1.Text = Nothing Or cbSection1.Text = Nothing Or txtRoom1.Text = Nothing Then
            txtDay1.Clear()
            txtRoom1.Clear()
            cbSubname1.Text = ""
            txtTime1.Clear()
            cbSection1.Text = ""
            cbYear1.Text = ""
            MsgBox("Sorry! Each field must have a value. Please try again.", MsgBoxStyle.Exclamation)
        Else
            Conb()
            Dim selectname As String = "Select SubCode from Subjects where SubName = @Subname"
            Using selectcommand As New OleDbCommand(selectname, conn)
                selectcommand.Parameters.AddWithValue("@Subname", cbSubname1.Text)
                Using reader As OleDbDataReader = selectcommand.ExecuteReader()
                    If reader.Read() Then ' Check if there are any results
                        Dim subcode As String = reader("SubCode").ToString()
                        Dim comm As OleDbCommand
                        comm = New OleDbCommand
                        comm.Connection = conn
                        comm.CommandText = "Insert into Schedule values('" & subcode & "', '" & cbSubname1.Text & "', '" & cbYear1.Text & "', '" & cbSection1.Text & "', '" & txtDay1.Text & "', '" & txtTime1.Text & "', '" & txtRoom1.Text & "','" & facID & "')"
                        comm.ExecuteNonQuery()
                    End If
                End Using
            End Using
            populate3()
            pAdd1.Hide()
            txtDay1.Clear()
            txtRoom1.Clear()
            txtTime1.Clear()
            cbSection1.Text = ""
            cbYear1.Text = ""
            cbSubname1.Text = ""
            btnAdd.Enabled = True
            DataGridView3.Enabled = True
        End If
    End Sub

    Private Sub btnCancel21_Click(sender As Object, e As EventArgs) Handles btnCancel1.Click
        pAdd1.Hide()
        txtDay1.Text = ""
        cbYear1.Text = ""
        cbSection1.Text = ""
        txtTime1.Text = ""
        cbSubname1.Text = ""
        btnAdd.Enabled = True
        DataGridView3.Enabled = True
    End Sub

    Private Sub btnUp2_Click(sender As Object, e As EventArgs) Handles btnUp2.Click
        If cbSubname2.Text = Nothing Or cbYear2.Text = Nothing Or cbSection2.Text = Nothing Or txtDay2.Text = Nothing Or txtRoom2.Text = Nothing Or txtTime2.Text = Nothing Then
            cbSubname2.Text = ""
            cbYear2.Text = ""
            cbSection2.Text = ""
            txtRoom2.Clear()
            txtDay2.Clear()
            txtTime2.Clear()
            btnAdd.Enabled = True
            DataGridView3.Enabled = True
            pUp2.Hide()
            MsgBox("Sorry! Each field must have a value. Please try again.", MsgBoxStyle.Exclamation)
        Else
            Conb()

            Dim comm As OleDbCommand
            comm = New OleDbCommand
            comm.Connection = conn
            comm.CommandText = "update Schedule set [Day] = '" & txtDay2.Text & "',[Time] = '" & txtTime2.Text & "',[Room] = '" & txtRoom2.Text & "' where [FacultyID] = '" & facID & "' and [SubName] = '" & cbSubname2.Text & "' and [Section] = '" & cbSection2.Text & "' and [Year] = '" & cbYear2.Text & "'"
            comm.ExecuteNonQuery()

            cbSubname2.Text = ""
            txtTime2.Clear()
            txtDay2.Clear()
            txtRoom2.Clear()
            cbYear2.Text = ""
            cbSection2.Text = ""
            populate3()
            pUp2.Hide()
            btnAdd.Enabled = True
            DataGridView3.Enabled = True
        End If
    End Sub

    Private Sub btnDel22_Click(sender As Object, e As EventArgs) Handles btnDel2.Click

        If cbSubname2.Text = Nothing Then
            pUp2.Hide()
            btnAdd.Enabled = True
            DataGridView3.Enabled = True
            MsgBox("Failed to Delete, Please try again")
        Else
            Conb()
            Dim comm As OleDbCommand
            comm = New OleDbCommand
            comm.Connection = conn
            comm.CommandText = "Delete * from Attendance where [SubName] = '" & cbSubname2.Text & "'"
            comm.ExecuteNonQuery()
            Dim comm3 As OleDbCommand
            comm3 = New OleDbCommand
            comm3.Connection = conn
            comm3.CommandText = "Delete * from Attendeds where [SubName] = '" & cbSubname2.Text & "'"
            comm3.ExecuteNonQuery()
            'Dim comm4 As OleDbCommand
            'comm4 = New OleDbCommand
            'comm4.Connection = conn
            'comm4.CommandText = "Delete * from Headers2 where [SubjectTitle] = '" & cbSubname2.Text & "'"
            'comm4.ExecuteNonQuery()

            Dim comm5 As OleDbCommand
            comm5 = New OleDbCommand
            comm5.Connection = conn
            comm5.CommandText = "Delete * from Schedule where [SubName] = '" & cbSubname2.Text & "' and [Year] = '" & cbYear2.Text & "' and [Section] = '" & cbSection2.Text & "' and [FacultyID] = '" & facID & "'"
            comm5.ExecuteNonQuery()

            cbSubname2.Text = ""
            txtTime2.Clear()
            txtDay2.Clear()
            txtRoom2.Clear()
            cbYear2.Text = ""
            cbSection2.Text = ""
            populate3()
            pUp2.Hide()
            btnAdd.Enabled = True
            DataGridView3.Enabled = True
        End If
    End Sub

    Private Sub btnCancel2_Click(sender As Object, e As EventArgs) Handles btnCancel2.Click
        pUp2.Hide()
        btnAdd.Enabled = True
        DataGridView3.Enabled = True
    End Sub

    Private Sub DataGridView3_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles DataGridView3.RowPostPaint
        Dim rowNumber As String = (e.RowIndex + 1).ToString()
        Dim rowHeaderBounds As New System.Drawing.Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y,
                                         DataGridView3.RowHeadersWidth - 4, e.RowBounds.Height)

        Dim textPosition As New System.Drawing.PointF(rowHeaderBounds.X + (rowHeaderBounds.Width - TextRenderer.MeasureText(rowNumber, DataGridView3.RowHeadersDefaultCellStyle.Font).Width) / 2,
                                   rowHeaderBounds.Y + (rowHeaderBounds.Height - TextRenderer.MeasureText(rowNumber, DataGridView3.RowHeadersDefaultCellStyle.Font).Height) / 2)

        e.Graphics.DrawString(rowNumber, DataGridView3.RowHeadersDefaultCellStyle.Font, SystemBrushes.ControlText, textPosition)
    End Sub

    Dim index As Integer
    Private Sub DataGridView3_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView3.CellContentClick
        Dim index2 As Integer
        If e.ColumnIndex = 0 Then
            index2 = e.RowIndex
            Dim selectedrow1 As DataGridViewRow
            selectedrow1 = DataGridView3.Rows(index2)
            Dim subcode As String = selectedrow1.Cells(2).Value.ToString()
            Dim subname As String = selectedrow1.Cells(3).Value.ToString()
            Dim years As String = selectedrow1.Cells(4).Value.ToString()
            Dim sections As String = selectedrow1.Cells(5).Value.ToString()
            Dim days As String = selectedrow1.Cells(6).Value.ToString()
            Dim times As String = selectedrow1.Cells(7).Value.ToString()
            Dim rooms As String = selectedrow1.Cells(8).Value.ToString()
            Dim newattendance As New Attendance2(facID, names, subcode, subname, years, sections, days, times, rooms)
            newattendance.Show()

        End If

        If e.ColumnIndex = 1 Then
            index = e.RowIndex
            Dim selectedrow As DataGridViewRow
            selectedrow = DataGridView3.Rows(index)

            cbSubname2.Text = selectedrow.Cells(3).Value.ToString()
            txtRoom2.Text = selectedrow.Cells(8).Value.ToString()
            cbYear2.Text = selectedrow.Cells(4).Value.ToString()
            cbSection2.Text = selectedrow.Cells(5).Value.ToString()
            txtDay2.Text = selectedrow.Cells(6).Value.ToString()
            txtTime2.Text = selectedrow.Cells(7).Value.ToString()
            pUp2.Show()
            If pAdd1.Visible Then
                pAdd1.Hide()
            End If
        End If
    End Sub

    Private Sub MySub_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        pUp2.Hide()
        pAdd1.Hide()
        txtDay1.Clear()
        txtRoom1.Clear()
        txtTime1.Clear()
        cbSection1.Text = ""
        cbYear1.Text = ""
        txtDay2.Clear()
        txtRoom2.Clear()
        cbSubname2.Text = ""
        txtTime2.Clear()
        cbSection2.Text = ""
        cbYear2.Text = ""
        btnAdd.Enabled = True
        DataGridView3.Enabled = True
    End Sub

    Private Sub MySub_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint
        If DataGridView3 IsNot Nothing Then
            DataGridView3.Columns("FacultyID").Visible = False
            DataGridView3.Columns("SubCode").HeaderText = "Subject Code"
            DataGridView3.Columns("SubName").HeaderText = "Subject Name"
            Dim columnIndex As Integer = 0
            Dim newDisplayIndex As Integer = DataGridView3.Columns.Count - 1
            DataGridView3.Columns(columnIndex).DisplayIndex = newDisplayIndex
            Dim columnIndex2 As Integer = 1
            Dim newDisplayIndex2 As Integer = DataGridView3.Columns.Count - 1
            DataGridView3.Columns(columnIndex2).DisplayIndex = newDisplayIndex2
        End If
    End Sub
End Class

'index = e.RowIndex
'Dim selectedrow As DataGridViewRow
'selectedrow = DataGridView3.Rows(index)
'lblYear.Text = selectedrow.Cells(6).Value.ToString()
'lblSec.Text = selectedrow.Cells(7).Value.ToString()
'da = New OleDbDataAdapter("Select Year, Section from Schedule where '" & selectedrow.ToString & "'", conn)
'dset = New DataSet
'da.Fill(dset, "Schedule")
'DataGridView3.DataSource = dset.Tables("Schedule").DefaultView

'Private Sub DataGridView3_CellClick(sender As Object, e As DataGridViewCellEventArgs)
'    'If e.ColumnIndex = 0 AndAlso e.RowIndex >= 0 Then
'    '    Dim selectedRow As DataGridViewRow = DataGridView3.Rows(e.RowIndex)
'    '    Dim subname As String = selectedRow.Cells(4).Value.ToString()
'    '    Dim years As String = selectedRow.Cells(5).Value.ToString()
'    '    Dim sections As String = selectedRow.Cells(6).Value.ToString()
'    '    Dim newAttendance As New Attendance2(facID, subname, years, sections)
'    '    newAttendance.Owner = Me
'    '    newAttendance.UpdateLabelsAndPopulateAttendance()
'    '    newAttendance.Show()
'    'End If
'    If e.ColumnIndex = 0 AndAlso e.RowIndex >= 0 Then
'        Dim selectedRow As DataGridViewRow = DataGridView3.Rows(e.RowIndex)
'        Dim subname As String = selectedRow.Cells(4).Value.ToString()
'        Dim years As String = selectedRow.Cells(5).Value.ToString()
'        Dim sections As String = selectedRow.Cells(6).Value.ToString() ' Use local variable 'section'
'        Dim newAttendance As New Attendance2(facID, subname, years, sections) ' Pass 'section' to Attendance2
'        newAttendance.Owner = Me
'        newAttendance.UpdateLabelsAndPopulateAttendance()
'        newAttendance.Show()
'    End If
'End Sub
'Private Sub DataGridView3_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DataGridView3.RowsAdded
'    ' Get the newly added row
'    Dim newRow As DataGridViewRow = DataGridView3.Rows(e.RowIndex)

'    ' Get the data from the new row
'    Dim subname As String = newRow.Cells(4).Value.ToString()
'    Dim years As String = newRow.Cells(5).Value.ToString()
'    Dim sections As String = newRow.Cells(6).Value.ToString()

'    ' Update the Attendance2 form with the new row data
'    Dim attendanceForm As Attendance2 = CType(Application.OpenForms("Attendance2"), Attendance2)
'    If attendanceForm IsNot Nothing Then
'        attendanceForm.AddNewRow(subname, years, sections)
'    End If
'End Sub
