Imports System.Drawing
Imports System.Net.NetworkInformation
Imports System.Windows.Forms
Imports AForge.Video
Imports AForge.Video.DirectShow
Imports ZXing
Imports System.Data.OleDb

Public Class Form2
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

    Dim videoSource As New VideoCaptureDevice()
    Dim barcodeReader As New BarcodeReader()
    Dim da As New OleDbDataAdapter
    Dim dset As New DataSet
    Dim comm As OleDbCommand

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles Me.Load
        DataGridView32.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
        For Each row As DataGridViewRow In DataGridView32.Rows
            row.Height = 100
        Next
        btnStart.Enabled = True
        btnStop.Enabled = False
        btnScan.Enabled = False
        cbSub21.Enabled = True
        Label30.Text = facID
        PictureBox1.BackColor = Color.Blue
        lbltotal.Text = DataGridView32.Rows.Count()
        Conb()
        DataGridView32.Columns("FacultyID").Visible = False
        Using connection As New OleDbConnection(ConnStr)
            connection.Open()

            Dim query As String = "select SubName from Schedule where FacultyID like '" & facID & "'"
            Using command As New OleDbCommand(query, connection)
                Dim adapter As New OleDbDataAdapter(command)

                Dim talble As New DataTable()
                adapter.Fill(talble)
                cbSub21.DataSource = talble
                cbSub21.DisplayMember = "SubName"
            End Using
        End Using
    End Sub
    Private Sub VideoSource_NewFrame(sender As Object, eventArgs As NewFrameEventArgs)
        eventArgs.Frame.RotateFlip(RotateFlipType.RotateNoneFlipX)
        PictureBox1.Image = DirectCast(eventArgs.Frame.Clone(), Bitmap)
    End Sub
    Private Sub cbSub21_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbSub21.SelectedIndexChanged

        da = New OleDbDataAdapter("Select * from Attendeds where FacultyID like '" & facID & "%' and SubName like '" & cbSub21.Text & "%'", conn)
        dset = New DataSet
        da.Fill(dset, "Attendeds")
        DataGridView32.DataSource = dset.Tables("Attendeds").DefaultView
        lbltotal.Text = DataGridView32.Rows.Count()
    End Sub
    Private Sub Label30_TextChanged(sender As Object, e As EventArgs) Handles Label30.TextChanged
        da = New OleDbDataAdapter("Select * from Attendeds where FacultyID like '" & facID & "%' and SubName like '" & cbSub21.Text & "%'", conn)
        dset = New DataSet
        da.Fill(dset, "Attendeds")
        DataGridView32.DataSource = dset.Tables("Attendeds").DefaultView
        lbltotal.Text = DataGridView32.Rows.Count()

    End Sub

    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        If cbSub21.Text = Nothing Then
            MsgBox("Please enter the Subject first Then Start again")
        Else

            Dim sql As String = "Select * from Attendance where FacultyID like '" & facID & "' and SubName like '" & cbSub21.Text & "'"
            da = New OleDbDataAdapter(sql, conn)
            dset = New DataSet
            da.Fill(dset, "Attendance")

            If dset.Tables("Attendance").Rows.Count > 0 Then
                If dset.Tables("Attendance").Rows(0).Item("FacultyID") = facID And dset.Tables("Attendance").Rows(0).Item("SubName") = cbSub21.Text Then


                    If videoSource Is Nothing Then
                        ' Initialize the camera
                        Dim videoDevices As FilterInfoCollection = New FilterInfoCollection(FilterCategory.VideoInputDevice)
                        If videoDevices.Count > 0 Then
                            videoSource = New VideoCaptureDevice(videoDevices(0).MonikerString)
                            AddHandler videoSource.NewFrame, AddressOf VideoSource_NewFrame
                            videoSource.Start()
                            btnStart.Enabled = False
                            btnStop.Enabled = True
                            btnScan.Enabled = True
                            cbSub21.Enabled = False
                        Else
                            MessageBox.Show("Failed to Scan Please Try Again")
                        End If
                    ElseIf Not videoSource.IsRunning Then
                        ' Start the camera if it's not already running
                        Dim videoDevices As FilterInfoCollection = New FilterInfoCollection(FilterCategory.VideoInputDevice)
                        If videoDevices.Count > 0 Then
                            videoSource = New VideoCaptureDevice(videoDevices(0).MonikerString)
                            AddHandler videoSource.NewFrame, AddressOf VideoSource_NewFrame
                            videoSource.Start()
                            btnStop.Enabled = True
                            btnStart.Enabled = False
                            btnScan.Enabled = True
                            cbSub21.Enabled = False
                        Else
                            MessageBox.Show("Failed to Scan Please Try Again")
                        End If

                    End If
                Else
                    MessageBox.Show("Please view the table first in you Schedule")

                End If
            Else
                MessageBox.Show("Please view the table first in you Schedule")
            End If
        End If
        lbltotal.Text = DataGridView32.Rows.Count()
    End Sub

    Private Sub btnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
       
            videoSource.SignalToStop()
            videoSource = Nothing
            btnStart.Enabled = True
            btnStop.Enabled = False
            PictureBox1.BackColor = Color.Blue
            btnScan.Enabled = False
        cbSub21.Enabled = True
        PictureBox1.Image = Nothing
    End Sub


    Private Function IsAttendanceRecordExist(value1 As String, value6 As String, conn As OleDbConnection) As Boolean
        Dim selectSql As String = "SELECT COUNT(*) FROM Attendeds WHERE StudentID = @StudentID And SubName = @SubName"
        Using command As New OleDbCommand(selectSql, conn)
            command.Parameters.AddWithValue("@StudentID", value1)
            command.Parameters.AddWithValue("@SubName", value6)
            Dim count As Integer = CInt(command.ExecuteScalar())
            Return count > 0
        End Using
    End Function

    Private Function IsStudentexist(studid As String, conn As OleDbConnection) As Boolean
        Dim selectSql As String = "SELECT COUNT(*) FROM Students WHERE StudentID = @StudentID"
        Using command As New OleDbCommand(selectSql, conn)
            command.Parameters.AddWithValue("@StudentID", studid)
            Dim count As Integer = CInt(command.ExecuteScalar())
            Return count > 0
        End Using
    End Function
    Private Function IsStudentexist2(studid As String, subnamer As String, facultysid As String, conn As OleDbConnection) As Boolean
        Dim selectSql As String = "SELECT COUNT(*) FROM Attendance WHERE StudentID = @StudentID and SubName = @Subname and FacultyID = @FacultyID"
        Using command As New OleDbCommand(selectSql, conn)
            command.Parameters.AddWithValue("@StudentID", studid)
            command.Parameters.AddWithValue("@Subname", subnamer)
            command.Parameters.AddWithValue("@FacultyID", facultysid)
            Dim count As Integer = CInt(command.ExecuteScalar())
            Return count > 0
        End Using
    End Function
    Private Function IsHeaderexist(datenows As String, faculids As String, subnames As String, conn As OleDbConnection) As Boolean
        Dim selectSql As String = "SELECT COUNT(*) FROM Headers WHERE FacultyID = @FacultyID and SubName = @Subname and ColHeader = @HeaderName"
        Conb()
        Using command As New OleDbCommand(selectSql, conn)
            command.Parameters.AddWithValue("@FacultyID", faculids)
            command.Parameters.AddWithValue("@Subname", subnames)
            command.Parameters.AddWithValue("@HeaderName", datenows)
            Dim count As Integer = CInt(command.ExecuteScalar())
            Return count > 0
        End Using
    End Function
    Public Function IsColumnExists(table1 As String, columnName As String, conn As OleDbConnection) As Boolean
        Dim schemaTable As DataTable
        Try
            ' Open the connection if it's not already open
            If conn.State <> ConnectionState.Open Then
                conn.Open()
            End If
            ' Get schema information for the specified table
            schemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, New Object() {Nothing, Nothing, table1, columnName})
            ' Check if the column exists
            If schemaTable.Rows.Count > 0 Then
                ' Column found
                Return True
            Else
                ' Column not found
                Return False
            End If
        Catch ex As Exception
            ' Handle any exceptions
            ' For example, log the exception
            Console.WriteLine("Error occurred: " & ex.Message)
            Return False ' Assume column doesn't exist if an error occurs
        Finally
            ' Close the connection
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Function

    Private Sub btnScan_Click(sender As Object, e As EventArgs) Handles btnScan.Click

        If PictureBox1.Image IsNot Nothing Then

            Dim result As ZXing.Result = barcodeReader.Decode(DirectCast(PictureBox1.Image, Bitmap))

            If result IsNot Nothing Then

                Conb()
                Dim studid As String = result.Text
                'Kung nage-Exist yung studentid sa Students Table
                If IsStudentexist(studid, conn) Then
                    If IsStudentexist2(studid, cbSub21.Text, facID, conn) Then

                        Dim datenows As String = Date.Now.ToString("MM/dd/yyyy")
                        Dim faculids As String = facID
                        Dim subnames As String = cbSub21.Text
                        Dim table1 As String = "Attendance"
                        Dim columns1 As String = "Column1"
                        Dim columns2 As String = "Column2"
                        Dim columns3 As String = "Column3"
                        Dim columns4 As String = "Column4"
                        Dim columns5 As String = "Column5"

                        If Not IsColumnExists(table1, columns1, conn) Then

                            'Dim comm As OleDbCommand
                            'Conb()
                            'comm = New OleDbCommand
                            'comm.Connection = conn
                            'comm.CommandText = "ALTER TABLE Attendance Add [" & columns1 & "] Varchar(255)"
                            'comm.ExecuteNonQuery()
                            'Dim comm0 As OleDbCommand
                            'comm0 = New OleDbCommand
                            'comm0.Connection = conn
                            'comm0.CommandText = "Insert into Headers2 values('" & faculids & "', '" & subnames & "', '" & columns1 & "', '" & datenows & "')"
                            'comm0.ExecuteNonQuery()
                            'Dim comm1 As OleDbCommand
                            'comm1 = New OleDbCommand
                            'comm1.Connection = conn
                            'comm1.CommandText = "update Attendance set [Column1] = '" & 1 & "' where FacultyID like '" & faculids & "' and SubjectName like '" & subnames & "' and StudentID like '" & studid & "'"
                            'comm1.ExecuteNonQuery()

                            'Dim selectSql1 As String = "SELECT StudentID, Year, Section FROM Students WHERE StudentID like @StudentID"
                            'Dim insertSql1 As String = "INSERT INTO Attendeds(StudentID, [Year], [Section], Timein, FacultyID, SubjectName) VALUES (@StudentID, @Year, @Section, @Timein, @FacultyID, @SubjectName)"

                            'Using selectCommand1 As New OleDbCommand(selectSql1, conn)
                            '    selectCommand1.Parameters.AddWithValue("@StudentID", studid)
                            '    Using reader1 As OleDbDataReader = selectCommand1.ExecuteReader()
                            '        While reader1.Read()
                            '            Dim value1 As String = reader1("StudentID").ToString()
                            '            Dim value2 As String = reader1("Year").ToString()
                            '            Dim value3 As String = reader1("Section").ToString()
                            '            Dim value4 As String = Date.Now.ToString("hh:mm:ss tt").ToUpper()
                            '            Dim value5 As String = faculids
                            '            Dim value6 As String = subnames
                            '            If Not IsAttendanceRecordExist(value1, value6, conn) Then
                            '                Using insertCommand As New OleDbCommand(insertSql1, conn)
                            '                    insertCommand.Parameters.AddWithValue("@StudentID", value1)
                            '                    insertCommand.Parameters.AddWithValue("@Year", value2)
                            '                    insertCommand.Parameters.AddWithValue("@Section", value3)
                            '                    insertCommand.Parameters.AddWithValue("@Timein", value4)
                            '                    insertCommand.Parameters.AddWithValue("@FacultyID", value5)
                            '                    insertCommand.Parameters.AddWithValue("@SubjectName", value6)
                            '                    insertCommand.ExecuteNonQuery()
                            '                    da = New OleDbDataAdapter("Select * from Attendeds where FacultyID like '" & faculids & "%'", conn)
                            '                    dset = New DataSet
                            '                    da.Fill(dset, "Attendeds")
                            '                    DataGridView32.DataSource = dset.Tables("Attendeds").DefaultView
                            '                    MessageBox.Show("Student ID: " & result.Text & " Successfully take the Attendance")
                            '                End Using
                            '            Else
                            '                MessageBox.Show("The student's attendance has already been recorded.")
                            '            End If
                            '        End While
                            '    End Using
                            'End Using
                        Else
                            Conb()
                            Dim comm0 As OleDbCommand
                            comm0 = New OleDbCommand
                            comm0.Connection = conn
                            comm0.CommandText = "Insert into Headers values('" & faculids & "', '" & subnames & "', '" & columns1 & "', '" & datenows & "')"
                            comm0.ExecuteNonQuery()

                            Dim query1 As String = "SELECT COUNT(Column1) FROM Attendance WHERE Column1 IS NOT NULL and FacultyID = '" & faculids & "' and SubName = '" & subnames & "' and StudentID = '" & studid & "'"
                            Dim count1 As Integer = 0
                            ' Execute the query to count non-null values
                            Using connection1 As New OleDbConnection(ConnStr)
                                Using command1 As New OleDbCommand(query1, connection1)
                                    connection1.Open()
                                    ' Execute the query and get the count
                                    count1 = Convert.ToInt32(command1.ExecuteScalar())
                                End Using
                            End Using
                            ' Check if the count is greater than zero, indicating that the "one" column has values
                            If count1 > 0 Then
                                If Not IsHeaderexist(datenows, faculids, subnames, conn) Then
                                    'Column2
                                    If Not IsColumnExists(table1, columns2, conn) Then

                                        Dim comm As OleDbCommand
                                        Conb()
                                        comm = New OleDbCommand
                                        comm.Connection = conn
                                        comm.CommandText = "ALTER TABLE Attendance Add [" & columns2 & "] Varchar(255)"
                                        comm.ExecuteNonQuery()
                                        Dim comm2 As OleDbCommand
                                        comm2 = New OleDbCommand
                                        comm2.Connection = conn
                                        comm2.CommandText = "Insert into Headers2 values('" & faculids & "', '" & subnames & "', '" & columns2 & "', '" & datenows & "')"
                                        comm2.ExecuteNonQuery()
                                        Dim comm1 As OleDbCommand
                                        comm1 = New OleDbCommand
                                        comm1.Connection = conn
                                        comm1.CommandText = "update Attendance set [Column2] = '" & "Present" & "' where FacultyID like '" & faculids & "' and SubName like '" & subnames & "' and StudentID like '" & studid & "'"
                                        comm1.ExecuteNonQuery()

                                        Dim selectSql2 As String = "SELECT StudentID, Year, Section FROM Students WHERE StudentID like @StudentID"
                                        Dim insertSql2 As String = "INSERT INTO Attendeds(StudentID, [Year], [Section], Timein, FacultyID, SubName) VALUES (@StudentID, @Year, @Section, @Timein, @FacultyID, @SubjectName)"

                                        Using selectCommand2 As New OleDbCommand(selectSql2, conn)
                                            selectCommand2.Parameters.AddWithValue("@StudentID", studid)
                                            Using reader2 As OleDbDataReader = selectCommand2.ExecuteReader()
                                                While reader2.Read()
                                                    Dim value1 As String = reader2("StudentID").ToString()
                                                    Dim value2 As String = reader2("Year").ToString()
                                                    Dim value3 As String = reader2("Section").ToString()
                                                    Dim value4 As String = Date.Now.ToString("hh:mm:ss tt").ToUpper()
                                                    Dim value5 As String = faculids
                                                    Dim value6 As String = subnames
                                                    If Not IsAttendanceRecordExist(value1, value6, conn) Then
                                                        Using insertCommand As New OleDbCommand(insertSql2, conn)
                                                            insertCommand.Parameters.AddWithValue("@StudentID", value1)
                                                            insertCommand.Parameters.AddWithValue("@Year", value2)
                                                            insertCommand.Parameters.AddWithValue("@Section", value3)
                                                            insertCommand.Parameters.AddWithValue("@Timein", value4)
                                                            insertCommand.Parameters.AddWithValue("@FacultyID", value5)
                                                            insertCommand.Parameters.AddWithValue("@SubjectName", value6)
                                                            insertCommand.ExecuteNonQuery()
                                                            da = New OleDbDataAdapter("Select * from Attendeds where FacultyID like '" & faculids & "%' and Subname like '" & subnames & "%'", conn)
                                                            dset = New DataSet
                                                            da.Fill(dset, "Attendeds")
                                                            DataGridView32.DataSource = dset.Tables("Attendeds").DefaultView
                                                            MessageBox.Show("Student ID: " & result.Text & " Successfully take the Attendance")
                                                        End Using
                                                    Else
                                                        MessageBox.Show("The student's attendance has already been recorded.")
                                                    End If
                                                End While
                                            End Using
                                        End Using
                                    Else
                                        Conb()
                                        Dim query2 As String = "SELECT COUNT(Column2) FROM Attendance WHERE Column2 IS NOT NULL and FacultyID = '" & faculids & "' and SubName = '" & subnames & "' and StudentID = '" & studid & "'"
                                        Dim count2 As Integer = 0
                                        ' Execute the query to count non-null values
                                        Using connection2 As New OleDbConnection(ConnStr)
                                            Using command2 As New OleDbCommand(query2, connection2)
                                                connection2.Open()
                                                ' Execute the query and get the count
                                                count2 = Convert.ToInt32(command2.ExecuteScalar())
                                            End Using
                                        End Using
                                        ' Check if the count is greater than zero, indicating that the "one" column has values
                                        If count2 > 0 Then
                                            If Not IsHeaderexist(datenows, faculids, subnames, conn) Then







                                            End If
                                        Else
                                            Conb()
                                            Dim comm2_2 As OleDbCommand
                                            comm2_2 = New OleDbCommand
                                            comm2_2.Connection = conn
                                            comm2_2.CommandText = "update Attendance set [Column2] = '" & "Present" & "' where FacultyID like '" & faculids & "' and SubName like '" & subnames & "' and StudentID like '" & studid & "'"
                                            comm2_2.ExecuteNonQuery()

                                            Dim selectSql2 As String = "SELECT StudentID, Year, Section FROM Students WHERE StudentID like @StudentID"
                                            Dim insertSql2 As String = "INSERT INTO Attendeds(StudentID, [Year], [Section], Timein, FacultyID, SubName) VALUES (@StudentID, @Year, @Section, @Timein, @FacultyID, @SubjectName)"

                                            Using selectCommand2 As New OleDbCommand(selectSql2, conn)
                                                selectCommand2.Parameters.AddWithValue("@StudentID", studid)
                                                Using reader2 As OleDbDataReader = selectCommand2.ExecuteReader()
                                                    While reader2.Read()
                                                        Dim value1 As String = reader2("StudentID").ToString()
                                                        Dim value2 As String = reader2("Year").ToString()
                                                        Dim value3 As String = reader2("Section").ToString()
                                                        Dim value4 As String = Date.Now.ToString("hh:mm:ss tt").ToUpper()
                                                        Dim value5 As String = faculids
                                                        Dim value6 As String = subnames
                                                        If Not IsAttendanceRecordExist(value1, value6, conn) Then
                                                            Using insertCommand As New OleDbCommand(insertSql2, conn)
                                                                insertCommand.Parameters.AddWithValue("@StudentID", value1)
                                                                insertCommand.Parameters.AddWithValue("@Year", value2)
                                                                insertCommand.Parameters.AddWithValue("@Section", value3)
                                                                insertCommand.Parameters.AddWithValue("@Timein", value4)
                                                                insertCommand.Parameters.AddWithValue("@FacultyID", value5)
                                                                insertCommand.Parameters.AddWithValue("@SubjectName", value6)
                                                                insertCommand.ExecuteNonQuery()
                                                                da = New OleDbDataAdapter("Select * from Attendeds where FacultyID like '" & faculids & "%' and SubName like '" & subnames & "%'", conn)
                                                                dset = New DataSet
                                                                da.Fill(dset, "Attendeds")
                                                                DataGridView32.DataSource = dset.Tables("Attendeds").DefaultView
                                                                MessageBox.Show("Student ID: " & result.Text & " Successfully take the Attendance")
                                                            End Using
                                                        Else
                                                            MessageBox.Show("The student's attendance has already been recorded.")
                                                        End If
                                                    End While
                                                End Using
                                            End Using
                                        End If
                                    End If

                                Else
                                    MsgBox("The Students must only take the attendance once per subject")

                                End If

                            Else
                                Conb()
                                Dim comm1_1 As OleDbCommand
                                comm1_1 = New OleDbCommand
                                comm1_1.Connection = conn
                                comm1_1.CommandText = "update Attendance set [Column1] = '" & "Present" & "' where FacultyID like '" & faculids & "' and SubName like '" & subnames & "' and StudentID like '" & studid & "'"
                                comm1_1.ExecuteNonQuery()

                                Dim selectSql1 As String = "SELECT StudentID, Year, Section FROM Students WHERE StudentID like @StudentID"
                                Dim insertSql1 As String = "INSERT INTO Attendeds(StudentID, [Year], [Section], Timein, FacultyID, SubName) VALUES (@StudentID, @Year, @Section, @Timein, @FacultyID, @SubjectName)"

                                Using selectCommand1 As New OleDbCommand(selectSql1, conn)
                                    selectCommand1.Parameters.AddWithValue("@StudentID", studid)
                                    Using reader1 As OleDbDataReader = selectCommand1.ExecuteReader()
                                        While reader1.Read()
                                            Dim value1 As String = reader1("StudentID").ToString()
                                            Dim value2 As String = reader1("Year").ToString()
                                            Dim value3 As String = reader1("Section").ToString()
                                            Dim value4 As String = Date.Now.ToString("hh:mm:ss tt").ToUpper()
                                            Dim value5 As String = faculids
                                            Dim value6 As String = subnames
                                            If Not IsAttendanceRecordExist(value1, value6, conn) Then
                                                Using insertCommand As New OleDbCommand(insertSql1, conn)
                                                    insertCommand.Parameters.AddWithValue("@StudentID", value1)
                                                    insertCommand.Parameters.AddWithValue("@Year", value2)
                                                    insertCommand.Parameters.AddWithValue("@Section", value3)
                                                    insertCommand.Parameters.AddWithValue("@Timein", value4)
                                                    insertCommand.Parameters.AddWithValue("@FacultyID", value5)
                                                    insertCommand.Parameters.AddWithValue("@SubjectName", value6)
                                                    insertCommand.ExecuteNonQuery()
                                                    da = New OleDbDataAdapter("Select * from Attendeds where FacultyID like '" & faculids & "%' and Subname like '" & subnames & "%'", conn)
                                                    dset = New DataSet
                                                    da.Fill(dset, "Attendeds")
                                                    DataGridView32.DataSource = dset.Tables("Attendeds").DefaultView
                                                    MessageBox.Show("Student ID: " & result.Text & " Successfully take the Attendance")
                                                End Using
                                            Else
                                                MessageBox.Show("The student's attendance has already been recorded.")
                                            End If
                                        End While
                                    End Using
                                End Using
                            End If
                        End If
                    Else
                        MessageBox.Show("Student does not already existed in Attendance Sheet")
                    End If
                Else
                    MessageBox.Show("Student does not exist")
                End If

            Else
                MessageBox.Show("Failed to Scan Please Try Again")
            End If

        Else
            MessageBox.Show("Failed to Scan Please Try Again")
        End If

        lbltotal.Text = DataGridView32.Rows.Count()
    End Sub

    Private Sub Form2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        If videoSource IsNot Nothing AndAlso videoSource.IsRunning Then
            videoSource.SignalToStop()
            videoSource = Nothing
            btnStart.Enabled = True
            btnStop.Enabled = False
            PictureBox1.BackColor = Color.Blue
            btnScan.Enabled = False
            cbSub21.Enabled = True
            PictureBox1.Image = Nothing
        Else
        End If
        lbltotal.Text = DataGridView32.Rows.Count()
    End Sub

    Private Sub Form2_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint
        cbSub21.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Conb()
        comm = New OleDbCommand
        comm.Connection = conn
        comm.CommandText = "Delete * from Attendeds where [SubName] = '" & cbSub21.Text & "'"
        comm.ExecuteNonQuery()

        da = New OleDbDataAdapter("Select * from Attendeds where FacultyID like '" & facID & "%'and SubName like '" & cbSub21.Text & "%'", conn)
        dset = New DataSet
        da.Fill(dset, "Attendeds")
        DataGridView32.DataSource = dset.Tables("Attendeds").DefaultView
        lbltotal.Text = DataGridView32.Rows.Count()
    End Sub

    Private Sub DataGridView32_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles DataGridView32.RowPostPaint
        Dim rowNumber As String = (e.RowIndex + 1).ToString()

        ' Get the bounds of the row header cell
        Dim rowHeaderBounds As New Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y,
                                         DataGridView32.RowHeadersWidth - 4, e.RowBounds.Height)

        ' Center the row number vertically within the row header cell bounds
        Dim textPosition As New PointF(rowHeaderBounds.X + (rowHeaderBounds.Width - TextRenderer.MeasureText(rowNumber, DataGridView32.RowHeadersDefaultCellStyle.Font).Width) / 2,
                                   rowHeaderBounds.Y + (rowHeaderBounds.Height - TextRenderer.MeasureText(rowNumber, DataGridView32.RowHeadersDefaultCellStyle.Font).Height) / 2)

        ' Draw the row number
        e.Graphics.DrawString(rowNumber, DataGridView32.RowHeadersDefaultCellStyle.Font, SystemBrushes.ControlText, textPosition)
    End Sub


End Class
'If Not IsColumnExists(table1, columns1, conn) Then

'Dim comm As OleDbCommand
'Conb()
'comm = New OleDbCommand
'comm.Connection = conn
'comm.CommandText = "ALTER TABLE Attendance Add [" & columns1 & "] Varchar(255)"
'comm.ExecuteNonQuery()
'Dim comm0 As OleDbCommand
'comm0 = New OleDbCommand
'comm0.Connection = conn
'comm0.CommandText = "Insert into Headers2 values('" & faculids & "', '" & subnames & "', '" & columns1 & "', '" & datenows & "')"
'comm0.ExecuteNonQuery()
'Dim comm1 As OleDbCommand
'comm1 = New OleDbCommand
'comm1.Connection = conn
'comm1.CommandText = "update Attendance set [Column1] = '" & 1 & "' where FacultyID like '" & faculids & "' and SubjectName like '" & subnames & "' and StudentID like '" & studid & "'"
'comm1.ExecuteNonQuery()

'Dim selectSql1 As String = "SELECT StudentID, Year, Section FROM Students WHERE StudentID like @StudentID"
'Dim insertSql1 As String = "INSERT INTO Attendeds(StudentID, [Year], [Section], Timein, FacultyID, SubjectName) VALUES (@StudentID, @Year, @Section, @Timein, @FacultyID, @SubjectName)"

'Using selectCommand1 As New OleDbCommand(selectSql1, conn)
'selectCommand1.Parameters.AddWithValue("@StudentID", studid)
'Using reader1 As OleDbDataReader = selectCommand1.ExecuteReader()
'While reader1.Read()
'Dim value1 As String = reader1("StudentID").ToString()
'Dim value2 As String = reader1("Year").ToString()
'Dim value3 As String = reader1("Section").ToString()
'Dim value4 As String = Date.Now.ToString("hh:mm:ss tt").ToUpper()
'Dim value5 As String = faculids
'Dim value6 As String = subnames
'If Not IsAttendanceRecordExist(value1, value6, conn) Then
'Using insertCommand As New OleDbCommand(insertSql1, conn)
'insertCommand.Parameters.AddWithValue("@StudentID", value1)
'insertCommand.Parameters.AddWithValue("@Year", value2)
'insertCommand.Parameters.AddWithValue("@Section", value3)
'insertCommand.Parameters.AddWithValue("@Timein", value4)
'insertCommand.Parameters.AddWithValue("@FacultyID", value5)
'insertCommand.Parameters.AddWithValue("@SubjectName", value6)
'insertCommand.ExecuteNonQuery()
'da = New OleDbDataAdapter("Select * from Attendeds where FacultyID like '" & faculids & "%'", conn)
'dset = New DataSet
'da.Fill(dset, "Attendeds")
'DataGridView32.DataSource = dset.Tables("Attendeds").DefaultView
'MessageBox.Show("Student ID: " & result.Text & " Successfully take the Attendance")
'End Using
'Else
'MessageBox.Show("The student's attendance has already been recorded.")
'End If
'End While
'End Using
'End Using
'Else
'Dim query1 As String = "SELECT COUNT(Column1) FROM Attendance WHERE Column1 IS NOT NULL and FacultyID = '" & faculids & "' and SubjectName = '" & subnames & "' and StudentID = '" & studid & "'"
'Dim count1 As Integer = 0
'' Execute the query to count non-null values
'Using connection1 As New OleDbConnection(ConnStr)
'Using command1 As New OleDbCommand(query1, connection1)
'connection1.Open()
'' Execute the query and get the count
'count1 = Convert.ToInt32(command1.ExecuteScalar())
'End Using
'End Using
'' Check if the count is greater than zero, indicating that the "one" column has values
'If count1 > 0 Then
'If Not IsHeaderexist(datenows, faculids, subnames, conn) Then
















'End If





'Else
'Conb()
'Dim comm1_1 As OleDbCommand
'comm1_1 = New OleDbCommand
'comm1_1.Connection = conn
'comm1_1.CommandText = "update Attendance set [Column1] = '" & 1 & "' where FacultyID like '" & faculids & "' and SubjectName like '" & subnames & "' and StudentID like '" & studid & "'"
'comm1_1.ExecuteNonQuery()

'Dim selectSql1 As String = "SELECT StudentID, Year, Section FROM Students WHERE StudentID like @StudentID"
'Dim insertSql1 As String = "INSERT INTO Attendeds(StudentID, [Year], [Section], Timein, FacultyID, SubjectName) VALUES (@StudentID, @Year, @Section, @Timein, @FacultyID, @SubjectName)"

'Using selectCommand1 As New OleDbCommand(selectSql1, conn)
'selectCommand1.Parameters.AddWithValue("@StudentID", studid)
'Using reader1 As OleDbDataReader = selectCommand1.ExecuteReader()
'While reader1.Read()
'Dim value1 As String = reader1("StudentID").ToString()
'Dim value2 As String = reader1("Year").ToString()
'Dim value3 As String = reader1("Section").ToString()
'Dim value4 As String = Date.Now.ToString("hh:mm:ss tt").ToUpper()
'Dim value5 As String = faculids
'Dim value6 As String = subnames
'If Not IsAttendanceRecordExist(value1, value6, conn) Then
'Using insertCommand As New OleDbCommand(insertSql1, conn)
'insertCommand.Parameters.AddWithValue("@StudentID", value1)
'insertCommand.Parameters.AddWithValue("@Year", value2)
'insertCommand.Parameters.AddWithValue("@Section", value3)
'insertCommand.Parameters.AddWithValue("@Timein", value4)
'insertCommand.Parameters.AddWithValue("@FacultyID", value5)
'insertCommand.Parameters.AddWithValue("@SubjectName", value6)
'insertCommand.ExecuteNonQuery()
'da = New OleDbDataAdapter("Select * from Attendeds where FacultyID like '" & faculids & "%'", conn)
'dset = New DataSet
'da.Fill(dset, "Attendeds")
'DataGridView32.DataSource = dset.Tables("Attendeds").DefaultView
'MessageBox.Show("Student ID: " & result.Text & " Successfully take the Attendance")
'End Using
'Else
'MessageBox.Show("The student's attendance has already been recorded.")
'End If
'End While
'End Using
'End Using
'End If
'End If