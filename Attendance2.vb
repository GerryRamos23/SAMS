Imports System.Data.OleDb
Imports System.Windows.Forms.VisualStyles
Imports ClosedXML.Excel
Imports iTextSharp.text.pdf
Imports System.IO
Imports iTextSharp.text
Public Class Attendance2
    Private ReadOnly facID As String
    Private ReadOnly names As String
    Private ReadOnly subcode As String
    Private ReadOnly subname As String
    Private ReadOnly years As String
    Private ReadOnly sections As String
    Private ReadOnly days As String
    Private ReadOnly times As String
    Private ReadOnly rooms As String
    Public Sub New(ByVal facultyID As String, ByVal Names1 As String, ByVal subcodes As String, ByVal subNames As String, ByVal Years As String, ByVal Sections As String, ByVal Days1 As String, ByVal Times1 As String, ByVal Rooms1 As String)
        InitializeComponent()
        Me.facID = facultyID
        Me.names = Names1
        Me.subcode = subcodes
        Me.subname = subNames
        Me.years = Years
        Me.sections = Sections
        Me.days = Days1
        Me.times = Times1
        Me.rooms = Rooms1
    End Sub
    Public Function GetFacultyID() As String
        Return facID
    End Function
    Public Function GetNames1() As String
        Return names
    End Function

    Public Function GetSubcode() As String
        Return subcode
    End Function
    Public Function GetSubName() As String
        Return subname
    End Function
    Public Function GetYears() As String
        Return years
    End Function
    Public Function GetSections() As String
        Return sections
    End Function
    Public Function GetDays1() As String
        Return days
    End Function
    Public Function GetTimes1() As String
        Return times
    End Function
    Public Function GetRooms() As String
        Return rooms
    End Function
    Dim da As New OleDbDataAdapter
    Dim dset As New DataSet
    Private Function InformationExists(facultyID As String, subjectname As String) As Boolean
        ' Query to retrieve the count of rows where either FacultyID or SubName matches the provided values
        Dim query As String = "SELECT COUNT(*) FROM Attendance WHERE FacultyID = @FacultyID And SubName = @SubName"

        ' Create an OleDbConnection object
        Using connection As New OleDbConnection(ConnStr)
            ' Create an OleDbCommand object with the query and connection
            Using command As New OleDbCommand(query, connection)
                ' Add parameters to the command to prevent SQL injection
                command.Parameters.AddWithValue("@FacultyID", facultyID)
                command.Parameters.AddWithValue("@SubName", subjectname)
                ' Open the connection
                connection.Open()
                ' Execute the scalar query and get the count of rows
                Dim count As Integer = CInt(command.ExecuteScalar())
                ' Return True if count is greater than 0, indicating that the information exists
                Return count > 0
            End Using
        End Using
    End Function
    Public Function IsColumnExists(tableName As String, columnName As String, connection As OleDbConnection) As Boolean
        Dim schemaTable As DataTable
        Try
            ' Open the connection if it's not already open
            If connection.State <> ConnectionState.Open Then
                connection.Open()
            End If
            ' Get schema information for the specified table
            schemaTable = connection.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, New Object() {Nothing, Nothing, tableName, columnName})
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
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function

    Public Function GetColumnValueAsString(tableName As String, columnName2 As String, connection As OleDbConnection) As String
        Try
            ' Open the connection if it's not already open
            If connection.State <> ConnectionState.Open Then
                connection.Open()
            End If
            ' Construct the SELECT query
            Dim query As String = $"SELECT {columnName2} FROM {tableName}"
            ' Execute the query
            Using command As New OleDbCommand(query, connection)
                ' Execute the command and get the result
                Dim result As Object = command.ExecuteScalar()

                ' Check if the result is not null or DBNull
                If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                    ' Convert the result to a string and return it
                    Return result.ToString()
                Else
                    ' If the result is null or DBNull, return an empty string
                    Return ""
                End If
            End Using
        Catch ex As Exception
            ' Handle any exceptions
            ' For example, display an error message
            MessageBox.Show("Error: " & ex.Message)
            Return "" ' Return an empty string in case of error
        Finally
            ' Close the connection
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function
    Private Sub Attendance2_Load(sender As Object, e As EventArgs) Handles Me.Load
        DataGridView31.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
        For Each row As DataGridViewRow In DataGridView31.Rows
            row.Height = 100
        Next
        'pAdd1.Hide()
        'btnAdd.Enabled = True
        btnExport.Enabled = True
        DataGridView31.Enabled = True
        Dim facultyID As String = facID
        Dim subjectname As String = subname
        Dim tables1 As String = "Attendance"
        Dim columns1 As String = "Column1"
        Dim columns2 As String = "Column2"
        DataGridView31.Columns("FacultyID").Visible = False
        DataGridView31.Columns("SubName").Visible = False
        DataGridView31.Columns("Column1").Visible = False
        DataGridView31.Columns("Column2").Visible = False
        DataGridView31.Columns("Column3").Visible = False
        DataGridView31.Columns("Column4").Visible = False
        DataGridView31.Columns("Column5").Visible = False
        DataGridView31.Columns("Column6").Visible = False
        DataGridView31.Columns("Column7").Visible = False
        DataGridView31.Columns("Column8").Visible = False
        DataGridView31.Columns("Column9").Visible = False
        DataGridView31.Columns("Column10").Visible = False
        For Each columns As DataGridViewColumn In DataGridView31.Columns
            columns.Width = 200
        Next
        ' Check if the information exists in the database
        Dim exists As Boolean = InformationExists(facultyID, subjectname)
        If exists Then
            Conb()

            If IsColumnExists(tables1, columns1, conn) Then
                Dim selects As String = "Select ColHeader from Headers where FacultyID like @ID and SubName like @SUBNAME and ColName like @COLUMN"
                Conb()
                Using selectcommand As New OleDbCommand(selects, conn)
                    selectcommand.Parameters.AddWithValue("@ID", facultyID)
                    selectcommand.Parameters.AddWithValue("@SUBNAME", subjectname)
                    selectcommand.Parameters.AddWithValue("@COLUMN", columns1)
                    Using reader As OleDbDataReader = selectcommand.ExecuteReader()
                        If reader.Read() Then ' Check if there are any results
                            DataGridView31.Columns("Column1").Visible = True
                            Dim value1 As String = reader("ColHeader").ToString()
                            DataGridView31.Columns("Column1").ReadOnly = True
                            DataGridView31.Columns("Column1").HeaderText = value1
                            'Dim query1 As String = "SELECT COUNT(Column1) FROM Attendance WHERE (Column1 IS NULL OR Column1 = '') AND FacultyID = '" & facultyID & "' AND SubName = '" & subjectname & "'"
                            'Dim count1 As Integer = 0
                            '' Execute the query to count null or empty values
                            'Using connection1 As New OleDbConnection(ConnStr)
                            '    Using command1 As New OleDbCommand(query1, connection1)
                            '        connection1.Open()
                            '        ' Execute the query and get the count
                            '        count1 = Convert.ToInt32(command1.ExecuteScalar())
                            '    End Using
                            'End Using
                            '' Check if the count is zero, indicating that there are no values or null values in "Column1"
                            'If count1 = 0 Then
                            '    ' No values or null values found
                            '    ' Your code here
                            '    Dim comm1 As OleDbCommand
                            '    comm1 = New OleDbCommand
                            '    comm1.Connection = conn
                            '    comm1.CommandText = "update Attendance set [Column1] = '" & 0 & "' where FacultyID like '" & facultyID & "' and SubName like '" & subjectname & "'"
                            '    comm1.ExecuteNonQuery()
                            'End If
                            Dim query1 As String = "UPDATE Attendance SET [Column1] = 'Absent' WHERE [Column1] IS NULL AND FacultyID = '" & facultyID & "' AND SubName = '" & subjectname & "'"
                            Dim affectedRows As Integer = 0

                            Using connection1 As New OleDbConnection(ConnStr)
                                Using command1 As New OleDbCommand(query1, connection1)
                                    connection1.Open()
                                    ' Execute the query and get the count of affected rows
                                    affectedRows = command1.ExecuteNonQuery()
                                End Using
                            End Using

                            If affectedRows > 0 Then
                                ' Rows with null values in "Column1" have been updated to 0
                                ' Your code here
                            End If

                        Else
                        End If
                    End Using
                End Using
            Else
            End If
            'If IsColumnExists(tables1, columns2, conn) Then
            '    Dim selects As String = "Select ColHeader from Headers where FacultyID like @ID and SubName like @SUBNAME and ColName like @COLUMN"
            '    Conb()
            '    Using conn As New OleDbConnection(ConnStr)
            '        conn.Open()
            '        Using selectcommand As New OleDbCommand(selects, conn)
            '            selectcommand.Parameters.AddWithValue("@ID", facultyID)
            '            selectcommand.Parameters.AddWithValue("@SUBNAME", subjectname)
            '            selectcommand.Parameters.AddWithValue("@COLUMN", columns2)
            '            Using reader As OleDbDataReader = selectcommand.ExecuteReader()
            '                If reader.Read() Then ' Check if there are any results
            '                    Dim value1 As String = reader("ColHeader").ToString()
            '                    DataGridView31.Columns("Column2").HeaderText = value1
            '                    DataGridView31.Columns("Column2").ReadOnly = True
            '                    DataGridView31.Columns("Column2").Visible = True
            '                Else
            '                End If
            '            End Using
            '        End Using
            '    End Using
            'Else

            'End If
        Else
            Dim selectSql As String = "SELECT StudentID, LastName, FirstName, MiddleName FROM Students WHERE Year like @Year AND Section like @Section"
            Dim insertSql As String = "INSERT INTO Attendance(FacultyID, SubName, StudentID, LastName, FirstName, MiddleName) VALUES (@FacultyID, @SubName, @StudentID, @LastName, @FirstName, @MiddleName)"
            Dim insertSql2 As String = "INSERT INTO AttendanceIDs(AttendnceID, FacultyID, [Year], [Section], GeneratedDate, SubName) VALUES (@AttendanceID, @FacultyID, @Year, @Section, @GeneratedDate, @SubName)"
            Conb()
            Using conn As New OleDbConnection(ConnStr)
                conn.Open()
                Using selectCommand As New OleDbCommand(selectSql, conn)
                    selectCommand.Parameters.AddWithValue("@Year", years)
                    selectCommand.Parameters.AddWithValue("@Section", sections)
                    Using reader As OleDbDataReader = selectCommand.ExecuteReader()
                        While reader.Read()
                            Dim value1 As String = facID
                            Dim value2 As String = subname
                            Dim value3 As String = reader("StudentID").ToString()
                            Dim value4 As String = reader("FirstName").ToString()
                            Dim value5 As String = reader("LastName").ToString()
                            Dim value6 As String = reader("MiddleName").ToString()
                            If Not IsAttendanceRecordExist(value3, value2, conn) Then
                                Using insertCommand As New OleDbCommand(insertSql, conn)
                                    insertCommand.Parameters.AddWithValue("@FacultyID", value1)
                                    insertCommand.Parameters.AddWithValue("@SubName", value2)
                                    insertCommand.Parameters.AddWithValue("@StudentID", value3)
                                    insertCommand.Parameters.AddWithValue("@LastName", value5)
                                    insertCommand.Parameters.AddWithValue("@FirstName", value4)
                                    insertCommand.Parameters.AddWithValue("@MiddleName", value6)
                                    insertCommand.ExecuteNonQuery()
                                    Dim gen As New Random
                                    Dim attendanceid As String = (gen.Next(100000))
                                    Dim datenows As String = Date.Now.ToString("MM/dd/yyyy")
                                    Using insertCommand2 As New OleDbCommand(insertSql2, conn)
                                        insertCommand2.Parameters.AddWithValue("@AttendanceID", attendanceid)
                                        insertCommand2.Parameters.AddWithValue("@FacultyID", value1)
                                        insertCommand2.Parameters.AddWithValue("@Year", years)
                                        insertCommand2.Parameters.AddWithValue("@Section", sections)
                                        insertCommand2.Parameters.AddWithValue("@GeneratedDate", datenows)
                                        insertCommand2.Parameters.AddWithValue("@SubName", value2)
                                        insertCommand2.ExecuteNonQuery()
                                    End Using
                                End Using
                            End If
                        End While
                    End Using
                End Using
            End Using
        End If

    End Sub
    Private Sub lblSubName_TextChanged(sender As Object, e As EventArgs) Handles lblSubName.TextChanged
        da = New OleDbDataAdapter("Select * from Attendance where SubName like '" & subname & "%' and FacultyID like '" & facID & "%'", conn)
        dset = New DataSet
        da.Fill(dset, "Attendance")
        DataGridView31.DataSource = dset.Tables("Attendance").DefaultView
    End Sub
    Private Sub Attendance2_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint
        lblSec.Text = sections
        lblYear.Text = years
        lblSubCode.Text = subcode
        lblSubName.Text = subname
        lblFacultyID.Text = facID
        lblDay.Text = days
        lblRoom.Text = rooms
        lblTime.Text = times
        'DataGridView31.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        'DataGridView31.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        For Each column As DataGridViewColumn In DataGridView31.Columns
            column.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
        DataGridView31.Columns("StudentID").ReadOnly = True
        DataGridView31.Columns("FirstName").ReadOnly = True
        DataGridView31.Columns("MiddleName").ReadOnly = True
        DataGridView31.Columns("LastName").ReadOnly = True
        DataGridView31.Columns("StudentID").HeaderText = "Student ID"
        DataGridView31.Columns("FirstName").HeaderText = "First Name"
        DataGridView31.Columns("MiddleName").HeaderText = "Middle Name"
        DataGridView31.Columns("LastName").HeaderText = "Last Name"
        'DataGridView31.Columns("Column1").HeaderText = ""
        'DataGridView31.Columns("Column2").HeaderText = ""
        'DataGridView31.Columns("Column3").HeaderText = ""
        'DataGridView31.Columns("Column4").HeaderText = ""
        'DataGridView31.Columns("Column5").HeaderText = ""
        'DataGridView31.Columns("Column6").HeaderText = ""
        'DataGridView31.Columns("Column7").HeaderText = ""
        'DataGridView31.Columns("Column8").HeaderText = ""
        'DataGridView31.Columns("Column9").HeaderText = ""
        'DataGridView31.Columns("Column10").HeaderText = ""
        DataGridView31.Columns("Column1").ReadOnly = True
        DataGridView31.Columns("Column2").ReadOnly = True
        DataGridView31.Columns("Column3").ReadOnly = True
        DataGridView31.Columns("Column4").ReadOnly = True
        DataGridView31.Columns("Column5").ReadOnly = True
        DataGridView31.Columns("Column6").ReadOnly = True
        DataGridView31.Columns("Column7").ReadOnly = True
        DataGridView31.Columns("Column8").ReadOnly = True
        DataGridView31.Columns("Column9").ReadOnly = True
        DataGridView31.Columns("Column10").ReadOnly = True
        DataGridView31.Sort(DataGridView31.Columns("LastName"), System.ComponentModel.ListSortDirection.Ascending)

    End Sub
    Private Function IsAttendanceRecordExist(studentID As String, Subjectnme As String, connection As OleDbConnection) As Boolean
        Dim selectSql As String = "SELECT COUNT(*) FROM Attendance WHERE StudentID = @StudentID And SubName = @SubName"
        Using command As New OleDbCommand(selectSql, connection)
            command.Parameters.AddWithValue("@StudentID", studentID)
            command.Parameters.AddWithValue("@SubjectName", Subjectnme)
            Dim count As Integer = CInt(command.ExecuteScalar())
            Return count > 0
        End Using
    End Function

    Private Sub DataGridView31_ColumnAdded(sender As Object, e As DataGridViewColumnEventArgs) Handles DataGridView31.ColumnAdded
        ' Get the name of the added column
        Dim columnName As String = e.Column.HeaderText

        ' Set the tooltip text to the column header value
        e.Column.HeaderCell.ToolTipText = columnName
    End Sub
    Private Sub DataGridView31_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles DataGridView31.RowPostPaint
        Dim rowNumber As String = (e.RowIndex + 1).ToString()

        ' Get the bounds of the row header cell
        Dim rowHeaderBounds As New System.Drawing.Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y,
                                         DataGridView31.RowHeadersWidth - 4, e.RowBounds.Height)

        ' Center the row number vertically within the row header cell bounds
        Dim textPosition As New System.Drawing.PointF(rowHeaderBounds.X + (rowHeaderBounds.Width - TextRenderer.MeasureText(rowNumber, DataGridView31.RowHeadersDefaultCellStyle.Font).Width) / 2,
                                   rowHeaderBounds.Y + (rowHeaderBounds.Height - TextRenderer.MeasureText(rowNumber, DataGridView31.RowHeadersDefaultCellStyle.Font).Height) / 2)

        ' Draw the row number
        e.Graphics.DrawString(rowNumber, DataGridView31.RowHeadersDefaultCellStyle.Font, SystemBrushes.ControlText, textPosition)


    End Sub
    'Private Sub DataGridView31_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView31.CellValueChanged

    'End Sub


    Private Sub DataGridView31_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles DataGridView31.CellValidating

    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click

        exporttopdf()
    End Sub

    'Private Sub DataGridView31_DefaultValuesNeeded(sender As Object, e As DataGridViewRowEventArgs) Handles DataGridView31.DefaultValuesNeeded
    '    Dim tables1 As String = "Attendance"
    '    Dim columns1 As String = "Column1"
    '    Dim columns2 As String = "Column2"
    '    Conb()

    '    If IsColumnExists(tables1, columns1, conn) Then
    '        e.Row.Cells("Column1").Value = "0"
    '    Else
    '    End If
    '    If IsColumnExists(tables1, columns2, conn) Then
    '        e.Row.Cells("Column2").Value = "0"
    '    Else
    '    End If
    'End Sub
    Private Sub exporttopdf()
        Dim sfd As New SaveFileDialog
        sfd.Filter = "PDF(*.pdf)|*.pdf"
        sfd.FileName = "AttedanceReport.pdf"
        If sfd.ShowDialog() = DialogResult.OK Then
            Dim docu As New Document(PageSize.A4, 20, 20, 20, 20)
            Dim writer As PdfWriter = PdfWriter.GetInstance(docu, New FileStream(sfd.FileName, FileMode.Create))


            docu.Open()
            docu.AddTitle("Attendance Report")
            docu.AddAuthor(facID)
            docu.AddSubject(subname & years & sections)

            'Dim table As New PdfPTable(2)
            'table.WidthPercentage = 100
            'table.SpacingBefore = 10

            'Dim imagePath As String = "pic1.png" ' Specify the path to your image file
            'Dim image As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(imagePath)
            ''image.Alignment = Element.ALIGN_LEFT
            'image.ScaleToFit(55, 55)

            'Dim cellImage As New PdfPCell(image)
            'cellImage.Border = PdfPCell.NO_BORDER
            'cellImage.HorizontalAlignment = Element.ALIGN_LEFT
            'table.AddCell(cellImage)
            'docu.Add(table)

            'Dim imagePath As String = "pic1.png" ' Specify the path to your image file
            'Dim image As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(imagePath)
            'image.Alignment = Element.ALIGN_LEFT
            'image.ScaleToFit(55, 55)
            'docu.Add(image)

            'Dim title As New Paragraph("Attendance Report")
            'title.Alignment = Element.ALIGN_CENTER
            'title.SpacingAfter = 20
            'docu.Add(title)

            'Dim subjects As New Paragraph("Subject: " & subname)
            'subjects.SpacingBefore = 5
            'subjects.Alignment = Element.ALIGN_LEFT
            'docu.Add(subjects)

            'Dim class1 As New Paragraph("Class:    " & years & " - " & sections)
            'class1.SpacingBefore = 5
            'class1.Alignment = Element.ALIGN_LEFT
            'docu.Add(class1)

            ''Dim sections1 As New Paragraph("Section: " & sections)
            ''sections1.SpacingBefore = 5
            ''sections1.Alignment = Element.ALIGN_LEFT
            ''docu.Add(sections1)

            'Dim descr As New Paragraph("The '1' represents Present and '0' for Absent.")
            'descr.SpacingBefore = 10
            'descr.Alignment = Element.ALIGN_CENTER
            'docu.Add(descr)

            'Dim visiblecolcount As Integer = DataGridView31.Columns.Cast(Of DataGridViewColumn)().Count(Function(c) c.Visible)
            'Dim pdftable As New PdfPTable(visiblecolcount)
            'pdftable.SpacingBefore = 20
            'pdftable.WidthPercentage = 50
            'pdftable.HorizontalAlignment = Element.ALIGN_LEFT
            'For Each column As DataGridViewColumn In DataGridView31.Columns
            '    If column.Visible Then
            '        pdftable.AddCell(New Phrase(column.HeaderText))
            '    End If
            'Next
            'For Each row As DataGridViewRow In DataGridView31.Rows
            '    For Each cell As DataGridViewCell In row.Cells
            '        If cell.OwningColumn.Visible Then
            '            pdftable.AddCell(cell.Value.ToString())
            '        End If
            '    Next
            'Next
            'docu.Add(pdftable)

            'Dim prepared As New Paragraph("Prepared by: " & names)
            'prepared.SpacingBefore = 25
            'prepared.Alignment = Element.ALIGN_LEFT
            'docu.Add(prepared)

            'Dim timeandate As New Paragraph("Printed date: " & Date.Now.ToString("MM/dd/yyyy"))
            'timeandate.SpacingBefore = 5
            'timeandate.Alignment = Element.ALIGN_RIGHT
            'docu.Add(timeandate)


            Dim table As New PdfPTable(3)
            table.WidthPercentage = 100
            table.SetWidths({1, 8, 2})

            Dim image As Image = Image.GetInstance("pic1.png")
            image.ScaleToFit(55, 55)
            Dim cell1 As New PdfPCell(image)
            cell1.Border = PdfPCell.NO_BORDER
            'cell1.PaddingRight = 10
            table.AddCell(cell1)

            Dim paragraph As New Paragraph()
            paragraph.Alignment = Element.ALIGN_LEFT
            paragraph.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12)
            paragraph.Add("UNIVERSITY OF PERPETUAL HELP COLLEGE OF PANGASINAN")
            paragraph.Add(Chunk.NEWLINE)
            paragraph.Add("STUDENT ATTENDANCE MONITORING SYSTEM")
            paragraph.Add(Chunk.NEWLINE)
            paragraph.Add("COLLEGE OF COMPUTER STUDIES")
            Dim cell2 As New PdfPCell(paragraph)
            cell2.PaddingTop = 10
            cell2.Border = PdfPCell.NO_BORDER
            table.AddCell(cell2)

            Dim gen As New Random
            Dim attendanceid As String = (gen.Next(100000))
            Dim attrepnum As New Paragraph()
            Dim insertSql2 As String = "INSERT INTO PrintHistory(PrintedID, FacultyID, SubName, [Year], [Section], PrintedDate) VALUES (@PrintID, @FacultyID, @SubName, @Year, @Section, @PrintedDate)"
            Dim datenows As String = Date.Now.ToString("MM/dd/yyyy")
            Using insertCommand2 As New OleDbCommand(insertSql2, conn)
                insertCommand2.Parameters.AddWithValue("@PrintID", attendanceid)
                insertCommand2.Parameters.AddWithValue("@FacultyID", facID)
                insertCommand2.Parameters.AddWithValue("@SubName", subname)
                insertCommand2.Parameters.AddWithValue("@Year", years)
                insertCommand2.Parameters.AddWithValue("@Section", sections)
                insertCommand2.Parameters.AddWithValue("@PrintedDate", datenows)
                insertCommand2.ExecuteNonQuery()
            End Using

            attrepnum.Alignment = Element.ALIGN_RIGHT
            Dim text1 As New Chunk("Attedance Record ID: " & attendanceid)
            text1.Font.Color = New BaseColor(0, 128, 0)
            attrepnum.Add(text1)
            Dim cell3 As New PdfPCell(attrepnum)
            cell3.Border = PdfPCell.NO_BORDER
            cell3.PaddingTop = 10
            table.AddCell(cell3)

            docu.Add(table)

            Dim table2 As New PdfPTable(1)
            table2.WidthPercentage = 100
            table2.SpacingBefore = 10

            ' Create a new cell with your text
            Dim paragraph2 As New Paragraph()
            paragraph2.Alignment = Element.ALIGN_CENTER
            paragraph2.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)
            Dim text As New Chunk("Attendance Record")
            text.Font.Color = New BaseColor(255, 255, 255)
            paragraph2.Add(text)
            Dim cell4 As New PdfPCell(paragraph2)
            cell4.Border = PdfPCell.NO_BORDER
            cell4.BackgroundColor = New BaseColor(3, 4, 94)
            cell4.HorizontalAlignment = Element.ALIGN_CENTER
            cell4.FixedHeight = 30
            ' Add the cell to the table
            table2.AddCell(cell4)
            docu.Add(table2)

            Dim facultyids As New Paragraph("Faculty ID:       " & facID)
            facultyids.SpacingBefore = 25
            facultyids.Alignment = Element.ALIGN_LEFT
            docu.Add(facultyids)

            Dim subjects As New Paragraph("Subject Name: " & subname)
            subjects.SpacingBefore = 5
            subjects.Alignment = Element.ALIGN_LEFT
            docu.Add(subjects)

            Dim class1 As New Paragraph("Class:               " & years & " - " & sections)
            class1.SpacingBefore = 5
            class1.Alignment = Element.ALIGN_LEFT
            docu.Add(class1)

            'Dim descr As New Paragraph("The '1' represents Present and '0' for Absent.")
            'descr.SpacingBefore = 10
            'descr.Alignment = Element.ALIGN_CENTER
            'docu.Add(descr)

            Dim visiblecolcount As Integer = DataGridView31.Columns.Cast(Of DataGridViewColumn)().Count(Function(c) c.Visible)
            Dim pdftable As New PdfPTable(visiblecolcount)
            pdftable.SpacingBefore = 25
            pdftable.WidthPercentage = 100
            pdftable.HorizontalAlignment = Element.ALIGN_LEFT

            For Each column As DataGridViewColumn In DataGridView31.Columns
                If column.Visible Then
                    pdftable.AddCell(New Phrase(column.HeaderText))
                End If
            Next
            For Each row As DataGridViewRow In DataGridView31.Rows
                For Each cell As DataGridViewCell In row.Cells
                    If cell.OwningColumn.Visible Then
                        pdftable.AddCell(cell.Value.ToString())

                    End If
                Next
            Next
            docu.Add(pdftable)

            Dim table4 As New PdfPTable(2)
            table4.WidthPercentage = 100
            table4.SpacingBefore = 25
            table4.SetWidths({5, 5})

            Dim prepared As New Paragraph("Prepared by: " & names)
            prepared.Alignment = Element.ALIGN_LEFT
            Dim cell5 As New PdfPCell(prepared)
            cell5.Border = PdfPCell.NO_BORDER

            table4.AddCell(cell5)

            Dim timeandate As New Paragraph("Printed date: " & Date.Now.ToString("MM/dd/yyyy"))
            timeandate.Alignment = Element.ALIGN_RIGHT
            Dim cell6 As New PdfPCell(timeandate)
            cell6.HorizontalAlignment = Element.ALIGN_RIGHT
            cell6.Border = PdfPCell.NO_BORDER
            table4.AddCell(cell6)

            docu.Add(table4)
            docu.Close()
            MessageBox.Show("PDF Exported successfully!", "Info")
        End If
    End Sub

End Class

'Private Sub pAdd1_Paint(sender As Object, e As PaintEventArgs)
'    btnAdd.Enabled = False
'    DataGridView31.Enabled = False
'    btnExport.Enabled = False

'End Sub

'Private Sub btnAdd1_Click(sender As Object, e As EventArgs)
'    If txtFName1.Text = Nothing Or txtID1.Text = Nothing Or txtLName1.Text = Nothing Then
'        txtLName1.Clear()
'        txtID1.Clear()
'        txtFName1.Clear()
'        MsgBox("Sorry! Each field must have a value. Please try again.", MsgBoxStyle.Exclamation)
'    Else
'        Conb()
'        Dim comm As OleDbCommand
'        comm = New OleDbCommand
'        comm.Connection = conn
'        comm.CommandText = "Insert into Attendance values('" & txtID1.Text & "', '" & txtFName1.Text & "', '" & txtLName1.Text & "', '" & subname & "', '" & facID & "', '" & "', '" & "', '" & "', '" & "', '" & "', '" & "', '" & "', '" & "', '" & "', '" & "')"
'        comm.ExecuteNonQuery()
'        da = New OleDbDataAdapter("Select * from Attendance where SubName like '" & subname & "%' and FacultyID like '" & facID & "%'", conn)
'        dset = New DataSet
'        da.Fill(dset, "Attendance")
'        DataGridView31.DataSource = dset.Tables("Attendance").DefaultView

'        txtLName1.Clear()
'        txtID1.Clear()
'        txtFName1.Clear()
'        pAdd1.Hide()
'        btnAdd.Enabled = True
'        btnExport.Enabled = True
'        DataGridView31.Enabled = True
'    End If
'End Sub

'Private Sub Attendance2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
'    pAdd1.Hide()
'    btnAdd.Enabled = True
'    btnExport.Enabled = True
'    DataGridView31.Enabled = True
'End Sub

'Private Sub btnAdd_Click(sender As Object, e As EventArgs)
'    pAdd1.Show()
'    btnAdd.Enabled = False
'    btnExport.Enabled = False
'    DataGridView31.Enabled = False
'End Sub

'Private Sub DataGridView31_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView31.CellEndEdit
'    For i As Integer = 0 To DataGridView31.Rows.Count - 1
'        Dim c1 As Double = DataGridView31.Rows(1).Cells(3).Value
'        Dim c2 As Double = DataGridView31.Rows(1).Cells(4).Value

'        Dim d1 As Double = c2 + c1
'        DataGridView31.Rows(1).Cells(5).Value = d1
'    Next
'End Sub
'If e.ColumnIndex = 7 Then
'    Dim cellValue As String = e.FormattedValue.ToString()
'    Dim isValidInteger As Integer
'    If Not Integer.TryParse(cellValue, isValidInteger) Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    ElseIf isValidInteger <> 0 AndAlso isValidInteger <> 1 Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    Else
'        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
'            Dim facultyID As String = DataGridView31.Rows(e.RowIndex).Cells("FacultyID").Value.ToString()
'            Dim subjectName As String = DataGridView31.Rows(e.RowIndex).Cells("SubjectName").Value.ToString()
'            Dim studentID As String = DataGridView31.Rows(e.RowIndex).Cells("StudentID").Value.ToString()
'            Dim comm2 As OleDbCommand
'            comm2 = New OleDbCommand
'            comm2.Connection = conn
'            comm2.CommandText = "update Attendance set [Attendance1] = '" & isValidInteger & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            comm2.ExecuteNonQuery()
'        End If
'    End If
'End If
'If e.ColumnIndex = 8 Then
'    Dim cellValue As String = e.FormattedValue.ToString()
'    Dim isValidInteger As Integer
'    If Not Integer.TryParse(cellValue, isValidInteger) Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    ElseIf isValidInteger <> 0 AndAlso isValidInteger <> 1 Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    Else
'        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
'            Dim facultyID As String = DataGridView31.Rows(e.RowIndex).Cells("FacultyID").Value.ToString()
'            Dim subjectName As String = DataGridView31.Rows(e.RowIndex).Cells("SubjectName").Value.ToString()
'            Dim studentID As String = DataGridView31.Rows(e.RowIndex).Cells("StudentID").Value.ToString()
'            Dim comm2 As OleDbCommand
'            comm2 = New OleDbCommand
'            comm2.Connection = conn
'            comm2.CommandText = "update Attendance set [Attendance2] = '" & isValidInteger & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            comm2.ExecuteNonQuery()
'        End If
'    End If
'End If
'If e.ColumnIndex = 9 Then
'    Dim cellValue As String = e.FormattedValue.ToString()
'    Dim isValidInteger As Integer
'    If Not Integer.TryParse(cellValue, isValidInteger) Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    ElseIf isValidInteger <> 0 AndAlso isValidInteger <> 1 Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    Else
'        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
'            Dim facultyID As String = DataGridView31.Rows(e.RowIndex).Cells("FacultyID").Value.ToString()
'            Dim subjectName As String = DataGridView31.Rows(e.RowIndex).Cells("SubjectName").Value.ToString()
'            Dim studentID As String = DataGridView31.Rows(e.RowIndex).Cells("StudentID").Value.ToString()
'            Dim comm2 As OleDbCommand
'            comm2 = New OleDbCommand
'            comm2.Connection = conn
'            comm2.CommandText = "update Attendance set [Attendance3] = '" & isValidInteger & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            comm2.ExecuteNonQuery()
'        End If
'    End If
'End If
'If e.ColumnIndex = 10 Then
'    Dim cellValue As String = e.FormattedValue.ToString()
'    Dim isValidInteger As Integer
'    If Not Integer.TryParse(cellValue, isValidInteger) Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    ElseIf isValidInteger <> 0 AndAlso isValidInteger <> 1 Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    Else
'        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
'            Dim facultyID As String = DataGridView31.Rows(e.RowIndex).Cells("FacultyID").Value.ToString()
'            Dim subjectName As String = DataGridView31.Rows(e.RowIndex).Cells("SubjectName").Value.ToString()
'            Dim studentID As String = DataGridView31.Rows(e.RowIndex).Cells("StudentID").Value.ToString()
'            Dim comm2 As OleDbCommand
'            comm2 = New OleDbCommand
'            comm2.Connection = conn
'            comm2.CommandText = "update Attendance set [Attendance4] = '" & isValidInteger & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            comm2.ExecuteNonQuery()
'        End If
'    End If
'End If
'If e.ColumnIndex = 11 Then
'    Dim cellValue As String = e.FormattedValue.ToString()
'    Dim isValidInteger As Integer
'    If Not Integer.TryParse(cellValue, isValidInteger) Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    ElseIf isValidInteger <> 0 AndAlso isValidInteger <> 1 Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    Else
'        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
'            Dim facultyID As String = DataGridView31.Rows(e.RowIndex).Cells("FacultyID").Value.ToString()
'            Dim subjectName As String = DataGridView31.Rows(e.RowIndex).Cells("SubjectName").Value.ToString()
'            Dim studentID As String = DataGridView31.Rows(e.RowIndex).Cells("StudentID").Value.ToString()
'            Dim comm2 As OleDbCommand
'            comm2 = New OleDbCommand
'            comm2.Connection = conn
'            comm2.CommandText = "update Attendance set [Attendance5] = '" & isValidInteger & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            comm2.ExecuteNonQuery()
'        End If
'    End If
'End If

'If e.ColumnIndex = 12 Then
'    Dim cellValue As String = e.FormattedValue.ToString()
'    Dim isValidInteger As Integer
'    If Not Integer.TryParse(cellValue, isValidInteger) Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    ElseIf isValidInteger <> 0 AndAlso isValidInteger <> 1 Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    Else
'        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
'            Dim facultyID As String = DataGridView31.Rows(e.RowIndex).Cells("FacultyID").Value.ToString()
'            Dim subjectName As String = DataGridView31.Rows(e.RowIndex).Cells("SubjectName").Value.ToString()
'            Dim studentID As String = DataGridView31.Rows(e.RowIndex).Cells("StudentID").Value.ToString()
'            Dim comm2 As OleDbCommand
'            comm2 = New OleDbCommand
'            comm2.Connection = conn
'            comm2.CommandText = "update Attendance set [Attendance6] = '" & isValidInteger & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            comm2.ExecuteNonQuery()
'        End If
'    End If
'End If
'If e.ColumnIndex = 13 Then
'    Dim cellValue As String = e.FormattedValue.ToString()
'    Dim isValidInteger As Integer
'    If Not Integer.TryParse(cellValue, isValidInteger) Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    ElseIf isValidInteger <> 0 AndAlso isValidInteger <> 1 Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    Else
'        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
'            Dim facultyID As String = DataGridView31.Rows(e.RowIndex).Cells("FacultyID").Value.ToString()
'            Dim subjectName As String = DataGridView31.Rows(e.RowIndex).Cells("SubjectName").Value.ToString()
'            Dim studentID As String = DataGridView31.Rows(e.RowIndex).Cells("StudentID").Value.ToString()
'            Dim comm2 As OleDbCommand
'            comm2 = New OleDbCommand
'            comm2.Connection = conn
'            comm2.CommandText = "update Attendance set [Attendance7] = '" & isValidInteger & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            comm2.ExecuteNonQuery()
'        End If
'    End If
'End If
'If e.ColumnIndex = 14 Then
'    Dim cellValue As String = e.FormattedValue.ToString()
'    Dim isValidInteger As Integer
'    If Not Integer.TryParse(cellValue, isValidInteger) Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    ElseIf isValidInteger <> 0 AndAlso isValidInteger <> 1 Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    Else
'        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
'            Dim facultyID As String = DataGridView31.Rows(e.RowIndex).Cells("FacultyID").Value.ToString()
'            Dim subjectName As String = DataGridView31.Rows(e.RowIndex).Cells("SubjectName").Value.ToString()
'            Dim studentID As String = DataGridView31.Rows(e.RowIndex).Cells("StudentID").Value.ToString()
'            Dim comm2 As OleDbCommand
'            comm2 = New OleDbCommand
'            comm2.Connection = conn
'            comm2.CommandText = "update Attendance set [Attendance8] = '" & isValidInteger & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            comm2.ExecuteNonQuery()
'        End If
'    End If
'End If
'If e.ColumnIndex = 15 Then
'    Dim cellValue As String = e.FormattedValue.ToString()
'    Dim isValidInteger As Integer
'    If Not Integer.TryParse(cellValue, isValidInteger) Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    ElseIf isValidInteger <> 0 AndAlso isValidInteger <> 1 Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    Else
'        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
'            Dim facultyID As String = DataGridView31.Rows(e.RowIndex).Cells("FacultyID").Value.ToString()
'            Dim subjectName As String = DataGridView31.Rows(e.RowIndex).Cells("SubjectName").Value.ToString()
'            Dim studentID As String = DataGridView31.Rows(e.RowIndex).Cells("StudentID").Value.ToString()
'            Dim comm2 As OleDbCommand
'            comm2 = New OleDbCommand
'            comm2.Connection = conn
'            comm2.CommandText = "update Attendance set [Attendance9] = '" & isValidInteger & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            comm2.ExecuteNonQuery()
'        End If
'    End If
'End If
'If e.ColumnIndex = 16 Then
'    Dim cellValue As String = e.FormattedValue.ToString()
'    Dim isValidInteger As Integer
'    If Not Integer.TryParse(cellValue, isValidInteger) Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    ElseIf isValidInteger <> 0 AndAlso isValidInteger <> 1 Then
'        e.Cancel = True
'        MessageBox.Show("Please enter 1 for Present or 0 for Absent")
'    Else
'        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
'            Dim facultyID As String = DataGridView31.Rows(e.RowIndex).Cells("FacultyID").Value.ToString()
'            Dim subjectName As String = DataGridView31.Rows(e.RowIndex).Cells("SubjectName").Value.ToString()
'            Dim studentID As String = DataGridView31.Rows(e.RowIndex).Cells("StudentID").Value.ToString()
'            Dim comm2 As OleDbCommand
'            comm2 = New OleDbCommand
'            comm2.Connection = conn
'            comm2.CommandText = "update Attendance set [Attendance10] = '" & isValidInteger & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            comm2.ExecuteNonQuery()
'        End If
'    End If
'End If

'Dim tableName As String = "Attendance"
'Dim columnName1 As String = "CheckBoxColumn1"
'Dim columnName11 As String = "Headersone"
'Dim columnName2 As String = "CheckBoxColumn2"
'Dim columnName22 As String = "Headerstwo"
'Dim columnName3 As String = "CheckBoxColumn3"
'Dim columnName33 As String = "Headersthree"
'Dim columnName4 As String = "CheckBoxColumn4"
'Dim columnName44 As String = "Headersfour"
'Dim columnName5 As String = "CheckBoxColumn5"
'Dim columnName55 As String = "Headersfive"
'Dim columnName6 As String = "CheckBoxColumn6"
'Dim columnName66 As String = "Headerssix"
'Dim columnName7 As String = "CheckBoxColumn7"
'Dim columnName77 As String = "Headersseven"
'Dim columnName8 As String = "CheckBoxColumn8"
'Dim columnName88 As String = "Headerseight"
'Dim columnName9 As String = "CheckBoxColumn9"
'Dim columnName99 As String = "Headersnine"
'Dim columnName10 As String = "CheckBoxColumn10"
'Dim columnName1010 As String = "Headersten"
'Conb()
'Using connection As New OleDbConnection(ConnStr)
'    If IsColumnExists(tableName, columnName1, connection) Then
'        Dim query As String = "Select COUNT(CheckBoxColumn1) FROM Attendance WHERE CheckBoxColumn1 Is Not NULL"
'        Dim count As Integer = 0
'        ' Execute the query to count non-null values
'        Using connection2 As New OleDbConnection(ConnStr)
'            Using command2 As New OleDbCommand(query, connection)
'                connection.Open()
'                ' Execute the query and get the count
'                count = Convert.ToInt32(command2.ExecuteScalar())
'            End Using
'        End Using
'        Dim columnValue As String
'        ' Check if the count is greater than zero, indicating that the "one" column has values
'        If count > 0 Then
'            ' The "one" column has values
'            DataGridView31.Columns("CheckBoxColumn1").Visible = True
'            Using connection3 As New OleDbConnection(ConnStr)
'                columnValue = GetColumnValueAsString(tableName, columnName11, connection3)
'            End Using
'            DataGridView31.Columns("CheckBoxColumn1").HeaderText = columnValue
'        End If
'    Else
'    End If
'End Using
'Using connection As New OleDbConnection(ConnStr)
'    If IsColumnExists(tableName, columnName1, connection) Then
'        Dim query As String = "Select COUNT(CheckBoxColumn1) FROM Attendance WHERE CheckBoxColumn1 Is Not NULL"
'        Dim count As Integer = 0
'        ' Execute the query to count non-null values
'        Using connection2 As New OleDbConnection(ConnStr)
'            Using command2 As New OleDbCommand(query, connection)
'                connection.Open()
'                ' Execute the query and get the count
'                count = Convert.ToInt32(command2.ExecuteScalar())
'            End Using
'        End Using
'        Dim columnValue As String
'        ' Check if the count is greater than zero, indicating that the "one" column has values
'        If count > 0 Then
'            ' The "one" column has values
'            DataGridView31.Columns("CheckBoxColumn1").Visible = True
'            Using connection3 As New OleDbConnection(ConnStr)
'                columnValue = GetColumnValueAsString(tableName, columnName11, connection3)
'            End Using
'            DataGridView31.Columns("CheckBoxColumn1").HeaderText = columnValue
'        End If
'    Else
'    End If
'End Using
'Private checkedState As New Dictionary(Of Integer, Boolean)()
'Private Sub AddCheckboxColumn(headerText As String)
'    ' Suspend layout updates to prevent flickering
'    DataGridView31.SuspendLayout()
'    Try
'        ' Check if the column header already exists
'        If ColumnHeaderExists(headerText) Then
'            MessageBox.Show("The Date already exists. Please enter a different Date", "Duplicate Date", MessageBoxButtons.OK, MessageBoxIcon.Error)
'            Return
'        End If
'        Static checkboxColumnCounter As Integer = 1
'        If checkboxColumnCounter <= 10 Then
'            Dim checkBoxColumn As New DataGridViewCheckBoxColumn()
'            checkBoxColumn.Name = "CheckBoxColumn1" & checkboxColumnCounter
'            checkBoxColumn.DefaultCellStyle.Padding = New Padding((checkBoxColumn.Width - 16) \ 2, 0, 0, 0)
'            checkBoxColumn.HeaderText = headerText
'            checkBoxColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter ' Set checkbox alignment
'            checkBoxColumn.ReadOnly = False
'            checkboxColumnCounter += 1
'            Dim columnname As String = checkBoxColumn.Name
'            Dim tablename As String = "Attendance"
'            'Conb()
'            'Using connection As New OleDbConnection(ConnStr)
'            '    If IsColumnExists(tablename, columnname, connection) Then
'            '        checkBoxColumn.Name = "CheckBoxColumn2"
'            '        DataGridView31.Columns.Add(checkBoxColumn)
'            '        checkBoxColumn.DefaultCellStyle.Padding = New Padding((checkBoxColumn.Width - 16) \ 2, 0, 0, 0)
'            '        checkBoxColumn.HeaderText = headerText
'            '        checkBoxColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter ' Set checkbox alignment
'            '        checkBoxColumn.ReadOnly = False
'            '        Dim columnname2 As String = checkBoxColumn.Name
'            '        'Using connection2 As New OleDbConnection(ConnStr)
'            '        '    If IsColumnExists(tablename, columnname2, connection2) Then
'            '        '        checkBoxColumn.Name = "CheckBoxColumn3"
'            '        '        DataGridView31.Columns.Add(checkBoxColumn)
'            '        '        checkBoxColumn.DefaultCellStyle.Padding = New Padding((checkBoxColumn.Width - 16) \ 2, 0, 0, 0)
'            '        '        checkBoxColumn.HeaderText = headerText
'            '        '        checkBoxColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter ' Set checkbox alignment
'            '        '        checkBoxColumn.ReadOnly = False
'            '        '        Dim columnname3 As String = checkBoxColumn.Name
'            '        '    Else
'            '        DataGridView31.Columns.Add(checkBoxColumn)
'            '                Dim comm As OleDbCommand
'            '                Conb()
'            '                comm = New OleDbCommand
'            '                comm.Connection = conn
'            '                comm.CommandText = "ALTER TABLE Attendance Add [" & columnname2 & "] Varchar(255)"
'            '                comm.ExecuteNonQuery()
'            '                For rowIndex2 As Integer = 0 To DataGridView31.Rows.Count - 1
'            '                    Dim facultyID As String = DataGridView31.Rows(rowIndex2).Cells("FacultyID").Value.ToString()
'            '                    Dim subjectName As String = DataGridView31.Rows(rowIndex2).Cells("SubjectName").Value.ToString()
'            '                    Dim studentID As String = DataGridView31.Rows(rowIndex2).Cells("StudentID").Value.ToString()
'            '                    Dim comm2 As OleDbCommand
'            '                    comm2 = New OleDbCommand
'            '                    comm2.Connection = conn
'            '            comm2.CommandText = "update Attendance Set [Headerstwo] = '" & checkBoxColumn.HeaderText & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            '            comm2.ExecuteNonQuery()
'            '                Next
'            '                For rowIndex As Integer = 0 To DataGridView31.Rows.Count - 1
'            '                    Dim studentIDs As Object = DataGridView31.Rows(rowIndex).Cells("StudentID").Value
'            '                    Dim subjectnamers As Object = DataGridView31.Rows(rowIndex).Cells("SubjectName").Value
'            '                    Dim facultIDs As Object = DataGridView31.Rows(rowIndex).Cells("FacultyID").Value
'            '                    If studentIDs IsNot Nothing AndAlso Not String.IsNullOrEmpty(studentIDs.ToString()) And subjectnamers IsNot Nothing AndAlso Not String.IsNullOrEmpty(subjectnamers.ToString()) And facultIDs IsNot Nothing AndAlso Not String.IsNullOrEmpty(facultIDs.ToString()) Then
'            '                        ' Set the value of the checkbox
'            '                        DataGridView31.Rows(rowIndex).Cells(checkBoxColumn.Name).Value = True ' Display checkbox
'            '                        checkedState(rowIndex) = False
'            '                    Else

'            '                        DataGridView31.Rows(rowIndex).Cells(checkBoxColumn.Name).Value = DBNull.Value ' Hide checkbox
'            '                    End If
'            '                Next

'            'End If
'            'End Using
'            'Else
'            DataGridView31.Columns.Add(checkBoxColumn)
'            'Dim comm As OleDbCommand
'            'Conb()
'            'comm = New OleDbCommand
'            'comm.Connection = conn
'            'comm.CommandText = "ALTER TABLE Attendance Add [" & columnname & "] Varchar(255)"
'            'comm.ExecuteNonQuery()
'            'For rowIndex2 As Integer = 0 To DataGridView31.Rows.Count - 1
'            '    Dim facultyID As String = DataGridView31.Rows(rowIndex2).Cells("FacultyID").Value.ToString()
'            '    Dim subjectName As String = DataGridView31.Rows(rowIndex2).Cells("SubjectName").Value.ToString()
'            '    Dim studentID As String = DataGridView31.Rows(rowIndex2).Cells("StudentID").Value.ToString()
'            '    Dim comm2 As OleDbCommand
'            '    comm2 = New OleDbCommand
'            '    comm2.Connection = conn
'            '    comm2.CommandText = "update Attendance set [Headersone] = '" & checkBoxColumn.HeaderText & "' where FacultyID like '" & facultyID & "' and SubjectName like '" & subjectName & "' and StudentID like '" & studentID & "'"
'            '    comm2.ExecuteNonQuery()
'            'Next
'            For rowIndex As Integer = 0 To DataGridView31.Rows.Count - 1
'                        Dim studentIDs As Object = DataGridView31.Rows(rowIndex).Cells("StudentID").Value
'                        Dim subjectnamers As Object = DataGridView31.Rows(rowIndex).Cells("SubjectName").Value
'                        Dim facultIDs As Object = DataGridView31.Rows(rowIndex).Cells("FacultyID").Value
'                If studentIDs IsNot Nothing AndAlso Not String.IsNullOrEmpty(studentIDs.ToString()) And subjectnamers IsNot Nothing AndAlso Not String.IsNullOrEmpty(subjectnamers.ToString()) And facultIDs IsNot Nothing AndAlso Not String.IsNullOrEmpty(facultIDs.ToString()) Then
'                    ' Set the value of the checkbox
'                    DataGridView31.Rows(rowIndex).Cells(checkBoxColumn.Name).Value = True ' Display checkbox
'                    checkedState(rowIndex) = False
'                Else

'                    DataGridView31.Rows(rowIndex).Cells(checkBoxColumn.Name).Value = DBNull.Value ' Hide checkbox
'                End If
'            Next

'            'End If
'            'End Using

'        Else
'            ' Display a message indicating that the maximum limit has been reached
'            MessageBox.Show("The maximum limit of 10 checkbox columns has been reached.", "Maximum Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Information)
'        End If
'    Finally
'        ' Resume layout updates
'        DataGridView31.ResumeLayout()
'    End Try
'End Sub
'Private Sub btnCol1_Click(sender As Object, e As EventArgs)
'    ' Get the selected date from the DateTimePicker
'    Dim selectedDate As Date = DateTimePicker1.Value.Date

'    ' Convert the selected date to a string to use as the column header text
'    Dim columnHeader As String = selectedDate.ToString("yyyy-MM-dd")
'    If ColumnHeaderExists(columnHeader) Then
'        MessageBox.Show("The date already exists. Please enter a different date", "Duplicate Date", MessageBoxButtons.OK, MessageBoxIcon.Error)
'        Return
'    End If

'    ' Call the function to add a checkbox column
'    'AddCheckboxColumn(columnHeader)

'End Sub