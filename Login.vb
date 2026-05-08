Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports System.Data.OleDb

Public Class Login

    Sub childform(ByVal panel As Form)
        PanelAll.Controls.Clear()
        panel.TopLevel = False
        panel.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        panel.Dock = DockStyle.Fill
        PanelAll.Controls.Add(panel)
        panel.Show()
    End Sub
    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Enabled = True
        Me.ActiveControl = Nothing
        If txtID.Text = "" Then
            txtID.Text = "ID number"
            txtID.ForeColor = Color.Gray
        End If

        If txtPcode.Text = "" Then
            txtPcode.Text = "Password"
            txtPcode.ForeColor = Color.Gray
        End If
        childform(About)
    End Sub

    '%Timer
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        TandD.Text = Date.Now.ToString("MM/dd/yyyy")
        'hh:     mm : ss tt
        Label9.Text = Date.Now.ToString("hh:mm:ss tt").ToUpper()
    End Sub
    Private Sub btnX_Click(sender As Object, e As EventArgs) Handles btnX.Click
        Me.Close()
    End Sub

    Private Sub txtID_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtID.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnLIn.PerformClick()
        End If
    End Sub

    Private Sub txtPcode_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPcode.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            btnLIn.PerformClick()
        End If
    End Sub
    Private Sub txtID_Click(sender As Object, e As EventArgs) Handles txtID.Click
        If txtID.Text = "ID number" Then
            txtID.Text = ""
            txtID.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtPcode_Click(sender As Object, e As EventArgs) Handles txtPcode.Click
        If txtPcode.Text = "Password" Then
            txtPcode.Text = ""
            txtPcode.PasswordChar = "•"
            txtPcode.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtPcode_Enter(sender As Object, e As EventArgs) Handles txtPcode.Enter
        txtPcode.ForeColor = Color.Black
        txtPcode.PasswordChar = "•"
        If txtPcode.Text = "Password" Then
            txtPcode.Text = ""
        End If
    End Sub

    Private Sub txtID_Leave(sender As Object, e As EventArgs) Handles txtID.Leave
        If txtID.Text = "" Then
            txtID.Text = "ID number"
            txtID.ForeColor = Color.Gray
        End If
    End Sub
    Private Sub txtPcode_Leave(sender As Object, e As EventArgs) Handles txtPcode.Leave

        If txtPcode.Text = "" Then
            txtPcode.PasswordChar = ""
            txtPcode.Text = "Password"
            txtPcode.ForeColor = Color.Gray
        End If

    End Sub

    Private Sub btnLIn_MouseHover(sender As Object, e As EventArgs) Handles btnLIn.MouseHover
        btnLIn.ForeColor = Color.Blue
    End Sub

    Private Sub btnLIn_MouseLeave(sender As Object, e As EventArgs) Handles btnLIn.MouseLeave
        btnLIn.ForeColor = Color.FromArgb(3, 4, 94)
    End Sub

    Private Sub txtID_KeyDown(sender As Object, e As KeyEventArgs) Handles txtID.KeyDown
        If e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Tab Then
            ' Prevent the default behavior of the Enter key (move to the next line)
            e.SuppressKeyPress = True

            ' Set focus to the next textbox
            txtPcode.Focus()
        End If
    End Sub

    '%Login Button
    Private Sub LIn_Click(sender As Object, e As EventArgs) Handles btnLIn.Click
        Dim da As OleDbDataAdapter
        Dim sql As String
        Dim sql2 As String
        Dim dset As DataSet



        If txtID.Text = Nothing Or txtPcode.Text = Nothing Then
            MsgBox("Failed to LogIn", MsgBoxStyle.Exclamation)

        Else
            Dim idnum, pword As String

            idnum = txtID.Text
            pword = txtPcode.Text

            sql = "select * from Main where IDNum = '" & idnum & "' and Password ='" & pword & "'"
            sql2 = "select * from Faculty where IDNum ='" & idnum & "' and Password ='" & pword & "'"
            Try
                Conb()

                da = New OleDbDataAdapter(sql, conn)
                dset = New DataSet
                da.Fill(dset, "Main")
                If dset.Tables("Main").Rows.Count > 0 Then
                    If dset.Tables("Main").Rows(0).Item("Password") = pword And dset.Tables("Main").Rows(0).Item("IDNum") = idnum Then
                        Dim selectname As String = "Select AdminID, FullName from Main where IDNum = @idnum"
                        Using comm As New OleDbCommand(selectname, conn)
                            comm.Parameters.AddWithValue("@idnum", idnum)
                            Using reader As OleDbDataReader = comm.ExecuteReader()
                                If reader.Read() Then ' Check if there are any results
                                    Dim names As String = reader("FullName").ToString()
                                    Dim adminID As String = reader("AdminID").ToString()
                                    Dim newform1 As New AdDash(adminID, names)

                                    newform1.Show()
                                End If
                            End Using
                        End Using
                        conn.Close()
                        Me.Hide()
                        txtID.Text = "ID number"
                        txtID.ForeColor = Color.Gray
                        txtPcode.PasswordChar = ""
                        txtPcode.Text = "Password"
                        txtPcode.ForeColor = Color.Gray

                    End If
                Else
                    Try
                        da = New OleDbDataAdapter(sql2, conn)
                        dset = New DataSet
                        da.Fill(dset, "Faculty")
                        If dset.Tables("Faculty").Rows.Count > 0 Then
                            If dset.Tables("Faculty").Rows(0).Item("Password") = pword And dset.Tables("Faculty").Rows(0).Item("IDNum") = idnum Then
                                'Dim facultyid As Integer = GetFacultyIDFromDatabase(id)
                                'SessionManger.FacultyID = facultyid
                                Dim selectname As String = "Select FacultyID, FullName from Faculty where IDNum = @idnum"
                                Using selectcommand As New OleDbCommand(selectname, conn)
                                    selectcommand.Parameters.AddWithValue("@idnum", idnum)
                                    Using reader As OleDbDataReader = selectcommand.ExecuteReader()
                                        If reader.Read() Then ' Check if there are any results
                                            Dim names As String = reader("FullName").ToString()
                                            Dim facID As String = reader("FacultyID").ToString()
                                            Dim newform1 As New InsDash(facID, names)
                                            newform1.Show()
                                        End If
                                    End Using
                                End Using

                                conn.Close()
                                Me.Hide()

                                txtID.Text = "ID number"
                                txtID.ForeColor = Color.Gray
                                txtPcode.PasswordChar = ""
                                txtPcode.Text = "Password"
                                txtPcode.ForeColor = Color.Gray

                            Else
                                MsgBox("Failed to Login")
                            End If
                        Else
                            MsgBox("Failed to LogIn")
                        End If
                        conn.Close()
                    Catch ex As Exception
                        MsgBox(ex.Message)

                    End Try

                End If
            Catch ex As Exception
                MsgBox(ex.Message)

            End Try

        End If

    End Sub


    Private Function InformationExists(idnum As String) As Boolean
        ' Query to retrieve the count of rows where either FacultyID or SubName matches the provided values
        Dim query As String = "SELECT COUNT(*) FROM Faculty WHERE IDNum = @IDNUM"

        ' Create an OleDbConnection object
        Using connection As New OleDbConnection(ConnStr)
            ' Create an OleDbCommand object with the query and connection
            Using command As New OleDbCommand(query, connection)
                ' Add parameters to the command to prevent SQL injection
                command.Parameters.AddWithValue("@IDNUM", idnum)
                ' Open the connection
                connection.Open()
                ' Execute the scalar query and get the count of rows
                Dim count As Integer = CInt(command.ExecuteScalar())
                ' Return True if count is greater than 0, indicating that the information exists
                Return count > 0
            End Using
        End Using
    End Function
    Private Sub UpdatePassword(idnum As String, newPassword As String)
        Try
            If InformationExists(idnum) Then
                Conb()
                Dim query As String = $"Update Faculty set [Password] = '{newPassword}' where [IDNum] = '{idnum}'"
                Dim cmd As OleDbCommand = New OleDbCommand(query, conn)
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                conn.Close()
                MsgBox("New password has been successfully updated", MsgBoxStyle.Information)
            Else
                Conb()
                Dim query As String = $"Update Main set [Password] = '{newPassword}' where [IDNum] = '{idnum}'"
                Dim cmd As OleDbCommand = New OleDbCommand(query, conn)
                cmd.ExecuteNonQuery()
                cmd.Dispose()
                conn.Close()
                MsgBox("New password has been successfully updated", MsgBoxStyle.Information)

            End If

        Catch ex As Exception
            MsgBox($"Error updating password: {ex.Message}", MsgBoxStyle.Exclamation)
        End Try
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim idname As String = InputBox("Enter your ID Number:")
        Dim password As String = InputBox("Enter your new password:")
        If idname = Nothing Or password = Nothing Then
        Else
            UpdatePassword(idname, password)
        End If

    End Sub


    Private Sub rbAbout_Click(sender As Object, e As EventArgs) Handles rbAbout.Click
        childform(About)
    End Sub



    Private Sub rbVision_Click(sender As Object, e As EventArgs) Handles rbVision.Click
        childform(Vision)
    End Sub

    Private Sub rbMission_Click(sender As Object, e As EventArgs) Handles rbMission.Click
        childform(Mission)
    End Sub
End Class
'Private Function GetFacultyIDFromDatabase(FacultyID As String) As Integer
'    Conb()
'    Using connection As New OleDbConnection(ConnStr)
'        Try
'            connection.Open()
'            Dim selectid As String = "Select FacultyID from Faculty where FacultyID = @id"
'            Using command As New OleDbCommand(selectid, connection)
'                command.Parameters.AddWithValue("@id", FacultyID)
'                Dim result As Object = command.ExecuteScalar()
'                If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
'                    Return Convert.ToInt32(result)
'                Else
'                    Return -1
'                End If
'            End Using

'        Catch ex As Exception
'            Return -1
'        End Try
'    End Using
'End Function
'    Dim classQuery As String = "SELECT * FROM Classes WHERE FacultyID = '" & userID & "'"

'    

'    ' Create OleDbDataAdapter objects to execute the queries
'    Dim classDataAdapter As New OleDbDataAdapter(classQuery, conn)
'    Dim scheduleDataAdapter As New OleDbDataAdapter(scheduleQuery, conn)
'    Dim attendanceDataAdapter As New OleDbDataAdapter(attendanceQuery, conn)

'    ' Create DataSet objects to hold the retrieved data
'    Dim classDataSet As New DataSet()
'    Dim scheduleDataSet As New DataSet()
'    Dim attendanceDataSet As New DataSet()

'' Fill the DataSet objects with data from the database
'classDataAdapter.Fill(classDataSet, "Classes")
'scheduleDataAdapter.Fill(scheduleDataSet, "Schedule")
'attendanceDataAdapter.Fill(attendanceDataSet, "Attendance")

'' Bind the data to DataGridViews or other controls for display
'DataGridView1.DataSource = classDataSet.Tables("Classes").DefaultView
'DataGridView2.DataSource = scheduleDataSet.Tables("Schedule").DefaultView
'DataGridView3.DataSource = attendanceDataSet.Tables("Attendance").DefaultView

'Imports System
'Imports System.Drawing
'Imports System.ComponentModel

'Private borderRadius As Integer = 19
'Private borderSize As Integer = 15
'Private borderColor As Color = Color.DarkBlue

''Front-end Design---- Begins
'Public Sub New()

'    ' This call is required by the designer.
'    InitializeComponent()

'    ' Add any initialization after the InitializeComponent() call.
'    Me.FormBorderStyle = FormBorderStyle.None
'    Me.Padding = New Padding(borderSize)
'End Sub

'<DllImport("user32.DLL", EntryPoint:="RealeaseCapture")>
'Private Shared Sub ReleaseCapture()
'End Sub
'<DllImport("user32.DLL", EntryPoint:="SendMessge")>
'Private Shared Sub SendMessage(ByVal hWnd As System.IntPtr, ByVal wMsg As Integer, ByVal wParam As Integer, ByVal lParam As Integer)
'End Sub

'Private Sub panelTitleBar_MouseDown(ByVal sender As Object, ByVal e As MouseEventArgs) Handles MyBase.MouseDown
'    ReleaseCapture()
'    SendMessage(Me.Handle, &H112, &HF012, 0)
'End Sub
'Protected Overrides ReadOnly Property CreateParams As CreateParams
'    Get
'        Dim cp As CreateParams = MyBase.CreateParams
'        cp.Style = cp.Style Or &H20000
'        Return cp
'    End Get
'End Property

'Private Function GetRoundedPath(rect As Rectangle, radius As Single) As GraphicsPath
'    Dim path As GraphicsPath = New GraphicsPath()
'    Dim curveSize As Single = radius * 2.0F
'    path.StartFigure()
'    path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90)
'    path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90)
'    path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90)
'    path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90)
'    Return path

'End Function
'Private Sub FormRegionAndBorder(form As Form, radius As Single, graph As Graphics, bordercolor As Color, bordersize As Single)
'    If Me.WindowState <> FormWindowState.Minimized Then
'        Using roundPath As GraphicsPath = GetRoundedPath(form.ClientRectangle, radius)
'            Using penBorder As Pen = New Pen(bordercolor, bordersize)
'                Using transform As Matrix = New Matrix()

'                    graph.SmoothingMode = SmoothingMode.AntiAlias
'                    form.Region = New Region(roundPath)
'                    If bordersize > 1 Then
'                        Dim rect As Rectangle = form.ClientRectangle
'                        Dim scaleX As Single = 1.0F - ((bordersize + 1) / rect.Width)
'                        Dim scaleY As Single = 1.0F - ((bordersize + 1) / rect.Height)
'                        transform.Scale(scaleX, scaleY)
'                        transform.Translate(bordersize / 1.6F, bordersize / 1.6F)
'                        graph.Transform = transform
'                        graph.DrawPath(penBorder, roundPath)
'                    End If
'                End Using
'            End Using
'        End Using
'    End If
'End Sub
'Private Sub DrawPath(rectForm As Rectangle, graphics As Graphics, color As Color)
'    Using roundPath As GraphicsPath = GetRoundedPath(rectForm, borderRadius)
'        Using penBoarder As Pen = New Pen(color, 3)
'            graphics.DrawPath(penBoarder, roundPath)
'        End Using
'    End Using
'End Sub
'Private Structure FormBoundsColors
'    Public TopLeftColor As Color
'    Public TopRightColor As Color
'    Public BottomLeftColor As Color
'    Public BottomRightColor As Color
'End Structure
'Private Function GetFormBoundsColos() As FormBoundsColors
'    Dim fbColor = New FormBoundsColors()
'    Using bmp = New Bitmap(1, 1)
'        Using graph As Graphics = Graphics.FromImage(bmp)
'            Dim rectBmp As New Rectangle(0, 0, 1, 1)
'            rectBmp.X = Me.Bounds.X - 1
'            rectBmp.Y = Me.Bounds.Y
'            graph.CopyFromScreen(rectBmp.Location, Point.Empty, rectBmp.Size)
'            fbColor.TopLeftColor = bmp.GetPixel(0, 0)
'            rectBmp.X = Me.Bounds.Right
'            rectBmp.Y = Me.Bounds.Y
'            graph.CopyFromScreen(rectBmp.Location, Point.Empty, rectBmp.Size)
'            fbColor.TopRightColor = bmp.GetPixel(0, 0)
'            rectBmp.X = Me.Bounds.X
'            rectBmp.Y = Me.Bounds.Bottom
'            graph.CopyFromScreen(rectBmp.Location, Point.Empty, rectBmp.Size)
'            fbColor.BottomLeftColor = bmp.GetPixel(0, 0)
'            rectBmp.X = Me.Bounds.Right
'            rectBmp.Y = Me.Bounds.Bottom
'            graph.CopyFromScreen(rectBmp.Location, Point.Empty, rectBmp.Size)
'            fbColor.BottomRightColor = bmp.GetPixel(0, 0)
'        End Using
'    End Using
'    Return fbColor
'End Function

'Private Sub ControlRegionAndBorder(control As Control, radius As Single, graph As Graphics, borderColor As Color)
'    Using roundPath As GraphicsPath = GetRoundedPath(control.ClientRectangle, radius)
'        Using penBorder As Pen = New Pen(borderColor, 1)
'            graph.SmoothingMode = SmoothingMode.AntiAlias
'            control.Region = New Region(roundPath)
'            graph.DrawPath(penBorder, roundPath)
'        End Using
'    End Using
'End Sub

'Private Sub Login_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
'    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
'    Dim rectForm As Rectangle = Me.ClientRectangle
'    Dim mWidth As Integer = rectForm.Width / 2
'    Dim mHeight As Integer = rectForm.Height / 2
'    Dim fbColor = GetFormBoundsColos()


'    DrawPath(rectForm, e.Graphics, fbColor.TopLeftColor)

'    Dim rectTopRight As New Rectangle(mWidth, rectForm.Y, mWidth, mHeight)
'    DrawPath(rectTopRight, e.Graphics, fbColor.TopRightColor)

'    Dim rectBottomLeft As New Rectangle(rectForm.X, rectForm.X + mHeight, mWidth, mHeight)
'    DrawPath(rectBottomLeft, e.Graphics, fbColor.BottomLeftColor)

'    Dim rectBottomRight As New Rectangle(mWidth, rectForm.Y + mHeight, mWidth, mHeight)
'    DrawPath(rectBottomRight, e.Graphics, fbColor.BottomRightColor)

'    FormRegionAndBorder(Me, borderRadius, e.Graphics, borderColor, borderSize)

'    'Dim g As Graphics = e.Graphics
'    'Dim pen As New Pen(Color.Yellow, 4.0)
'    'For Each ctr As Control In Me.Controls
'    '    If TypeOf ctr Is TextBox Then
'    '        g.DrawRectangle(pen, New _
'    '        Rectangle(ctr.Location, ctr.Size))
'    '    End If
'    'Next
'    'pen.Dispose()
'End Sub

'Private Sub Login_ResizeEnd(sender As Object, e As EventArgs) Handles MyBase.ResizeEnd
'    Me.Invalidate()
'End Sub

'Private Sub Login_SizeChanged(sender As Object, e As EventArgs) Handles MyBase.SizeChanged
'    Me.Invalidate()
'End Sub

'Private Sub Login_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
'    Me.Invalidate()
'End Sub

'Private Sub PanelContainer_Paint(sender As Object, e As PaintEventArgs) Handles PanelContainer.Paint
'    ControlRegionAndBorder(PanelContainer, borderRadius - (borderSize / 2.0F), e.Graphics, borderColor)
'End Sub
'For Login
