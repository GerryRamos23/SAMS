Imports System.Data.OleDb
Imports QRCoder
Public Class StudentsAll
    Dim da As New OleDbDataAdapter
    Dim dset As New DataSet
    Dim comm As OleDbCommand

    Function populate2()
        da = New OleDbDataAdapter("Select * from Students", conn)
        dset = New DataSet
        da.Fill(dset, "Students")

        DataGridView2.DataSource = dset.Tables("Students").DefaultView
        Return True
    End Function

    Private Sub StudentsAll_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
        For Each row As DataGridViewRow In DataGridView2.Rows
            row.Height = 100
        Next

        populate2()
        If DataGridView2 IsNot Nothing Then
            ' Access and set properties of DataGridView columns
            DataGridView2.Columns("StudentID").HeaderText = "Student ID"
            DataGridView2.Columns("FirstName").HeaderText = "First Name"
            DataGridView2.Columns("LastName").HeaderText = "Last Name"
            DataGridView2.Columns("MiddleName").HeaderText = "Middle Name"

        End If
        Dim columnIndex As Integer = 0
        Dim newDisplayIndex As Integer = DataGridView2.Columns.Count - 1
        DataGridView2.Columns(columnIndex).DisplayIndex = newDisplayIndex
        Dim columnIndex2 As Integer = 1
        Dim newDisplayIndex2 As Integer = DataGridView2.Columns.Count - 1
        DataGridView2.Columns(columnIndex2).DisplayIndex = newDisplayIndex2
        pAdd1.Hide()
        pUpdate2.Hide()
        pQrcodes.Hide()
        btnAdd.Enabled = True
        txtSearch.Enabled = True
        DataGridView2.Enabled = True
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        da = New OleDbDataAdapter("Select * from Students where StudentID like '" & txtSearch.Text & "%' or Year like '" & txtSearch.Text & "%' or Section like '" & txtSearch.Text & "%' or FirstName like '" & txtSearch.Text & "%' or LastName like '" & txtSearch.Text & "%' or MiddleName like '" & txtSearch.Text & "%'", conn)
        dset = New DataSet
        da.Fill(dset, "Students")
        DataGridView2.DataSource = dset.Tables("Students").DefaultView
    End Sub

    Private Sub pAdd1_Paint(sender As Object, e As PaintEventArgs) Handles pAdd1.Paint
        cbSection1.DropDownStyle = ComboBoxStyle.DropDownList
        cbYear1.DropDownStyle = ComboBoxStyle.DropDownList
        btnAdd.Enabled = False
        DataGridView2.Enabled = False
        txtSearch.Enabled = False
    End Sub

    Private Sub cbSection1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cbSection1.KeyPress
        e.Handled = True
    End Sub

    Private Sub cbSection21_TextUpdate(sender As Object, e As EventArgs) Handles cbSection1.TextUpdate
        If cbSection1.FindString(cbSection1.Text) < 0 Then
            cbSection1.Text = ""
        End If
    End Sub
    Private Sub cbYear1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cbYear1.KeyPress
        e.Handled = True
    End Sub

    Private Sub cbYear21_TextUpdate(sender As Object, e As EventArgs) Handles cbYear1.TextUpdate
        If cbYear1.FindString(cbYear1.Text) < 0 Then
            cbYear1.Text = ""
        End If
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If pUpdate2.Visible Then
            pUpdate2.Hide()
        End If
        If pQrcodes.Visible Then
            pQrcodes.Hide()
        End If
        pAdd1.Show()
    End Sub

    Private Sub btnAdd1_Click(sender As Object, e As EventArgs) Handles btnAdd1.Click
        If txtMName1.Text = Nothing Or txtLName1.Text = Nothing Or txtFName1.Text = Nothing Or txtID1.Text = Nothing Or cbYear1.Text = Nothing Or cbSection1.Text = Nothing Then
            txtID1.Clear()
            txtFName1.Clear()
            txtLName1.Clear()
            txtMName1.Clear()
            cbSection1.Text = ""
            cbYear1.Text = ""
            MsgBox("Sorry! Each field must have a value. Please try again.", MsgBoxStyle.Exclamation)
        Else
            Conb()
            Dim comm As OleDbCommand
            comm = New OleDbCommand
            comm.Connection = conn
            comm.CommandText = "Insert into Students values('" & txtID1.Text & "', '" & txtLName1.Text & "', '" & txtFName1.Text & "', '" & txtMName1.Text & "', '" & cbYear1.Text & "', '" & cbSection1.Text & "')"
            comm.ExecuteNonQuery()
            txtID1.Clear()
            txtFName1.Clear()
            txtLName1.Clear()
            txtMName1.Clear()
            cbSection1.Text = ""
            cbYear1.Text = ""
            populate2()
            pAdd1.Hide()
            btnAdd.Enabled = True
            DataGridView2.Enabled = True
            txtSearch.Enabled = True
        End If
    End Sub

    Private Sub btnCancel1_Click(sender As Object, e As EventArgs) Handles btnCancel1.Click
        pAdd1.Hide()
        btnAdd.Enabled = True
        DataGridView2.Enabled = True
        txtSearch.Enabled = True
        txtID1.Clear()
        txtFName1.Clear()
        txtLName1.Clear()
        txtMName1.Clear()
        cbSection1.Text = ""
        cbYear1.Text = ""
    End Sub

    Dim index As Integer
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick

        index = e.RowIndex
        Dim selectedrow As DataGridViewRow
        selectedrow = DataGridView2.Rows(index)
        If e.ColumnIndex = 0 Then
            pUpdate2.Show()
            If pAdd1.Visible Then
                pAdd1.Hide()
            End If
            If pQrcodes.Visible Then
                pQrcodes.Hide()
            End If
            txtFName2.Text = selectedrow.Cells(4).Value.ToString()
            txtLName2.Text = selectedrow.Cells(3).Value.ToString()
            txtMName2.Text = selectedrow.Cells(5).Value.ToString()
            txtID2.Text = selectedrow.Cells(2).Value.ToString()
            cbYear2.Text = selectedrow.Cells(6).Value.ToString()
            cbSection2.Text = selectedrow.Cells(7).Value.ToString()
        End If
        If e.ColumnIndex = 1 Then
            pQrcodes.Show()
            If pUpdate2.Visible Then
                pUpdate2.Hide()
            End If
            If pAdd1.Visible Then
                pAdd1.Hide()
            End If
            Dim stid As String = selectedrow.Cells(2).Value.ToString()
            Dim gen As New QRCodeGenerator
            Dim data = gen.CreateQrCode(stid, QRCodeGenerator.ECCLevel.Q)
            Dim code As New QRCode(data)
            Pic.Image = code.GetGraphic(5)
            Label19.Text = selectedrow.Cells(4).Value.ToString()
            Label20.Text = selectedrow.Cells(3).Value.ToString()
            Label18.Text = selectedrow.Cells(2).Value.ToString()
            Label21.Text = selectedrow.Cells(6).Value.ToString()
            Label22.Text = selectedrow.Cells(7).Value.ToString()
            Label25.Text = selectedrow.Cells(5).Value.ToString()
        End If

    End Sub

    Private Sub btnUpdte2U_Click(sender As Object, e As EventArgs) Handles btnUpdate2U.Click
        If txtMName2.Text = Nothing Or txtID2.Text = Nothing Or txtFName2.Text = Nothing Or txtLName2.Text = Nothing Or cbYear2.Text = Nothing Or cbSection2.Text = Nothing Then
            txtFName2.Clear()
            txtLName2.Clear()
            txtMName2.Clear()
            txtID2.Clear()
            cbYear2.Text = ""
            cbSection2.Text = ""
            pUpdate2.Hide()
            btnAdd.Enabled = True
            DataGridView2.Enabled = True
            txtSearch.Enabled = True
            MsgBox("Sorry! Each field must have a value. Please try again.", MsgBoxStyle.Exclamation)
        Else
            Conb()
            comm = New OleDbCommand
            comm.Connection = conn
            comm.CommandText = "update Students set  [LastName] = '" & txtLName2.Text & "',[FirstName] = '" & txtFName2.Text & "',[MiddleName] = '" & txtMName2.Text & "', [Year] = '" & cbYear2.Text & "', [Section] = '" & cbSection2.Text & "' where [StudentID] = '" & txtID2.Text & "'"
            comm.ExecuteNonQuery()
            txtFName2.Clear()
            txtLName2.Clear()
            txtMName2.Clear()
            txtID2.Clear()
            cbYear2.Text = ""
            cbSection2.Text = ""
            populate2()
            pUpdate2.Hide()
            btnAdd.Enabled = True
            DataGridView2.Enabled = True
            txtSearch.Enabled = True
        End If

    End Sub

    Private Sub btnDel2_Click(sender As Object, e As EventArgs) Handles btnDel2.Click
        If txtID2.Text = Nothing Then
            pUpdate2.Hide()
            btnAdd.Enabled = True
            DataGridView2.Enabled = True
            txtSearch.Enabled = True
            MsgBox("Failed to Delete, Please try again")
        Else
            Conb()
            comm = New OleDbCommand
            comm.Connection = conn
            comm.CommandText = "Delete from Students where [StudentID] = '" & txtID2.Text & "'"
            comm.ExecuteNonQuery()
            txtFName2.Clear()
            txtLName2.Clear()
            txtMName2.Clear()
            txtID2.Clear()
            cbYear2.Text = ""
            cbSection2.Text = ""
            populate2()
            pUpdate2.Hide()
            btnAdd.Enabled = True
            DataGridView2.Enabled = True
            txtSearch.Enabled = True
        End If
    End Sub
    Private Sub btnCncel2_Click(sender As Object, e As EventArgs) Handles btnCncel2.Click
        pUpdate2.Hide()
        btnAdd.Enabled = True
        DataGridView2.Enabled = True
        txtSearch.Enabled = True

        txtFName2.Clear()
        txtLName2.Clear()
        txtMName2.Clear()
        txtID2.Clear()
        cbYear2.Text = ""
        cbSection2.Text = ""
    End Sub
    Private Sub pQrcodes_Paint_1(sender As Object, e As PaintEventArgs) Handles pQrcodes.Paint
        pAdd1.Hide()
        pUpdate2.Hide()
        btnAdd.Enabled = False
        DataGridView2.Enabled = False
        txtSearch.Enabled = False
    End Sub

    Private Sub btnSaveFile_Click_1(sender As Object, e As EventArgs) Handles btnSaveFile.Click
        Dim sd As New SaveFileDialog
        sd.Filter = "PNG|*.png"
        If sd.ShowDialog() = DialogResult.OK Then
            Pic.Image.Save(sd.FileName, Imaging.ImageFormat.Png)
            MessageBox.Show("Qr Code saved successfully!", "Info")
        End If
    End Sub
    Private Sub pUpdate2_Paint(sender As Object, e As PaintEventArgs) Handles pUpdate2.Paint
        btnAdd.Enabled = False
        DataGridView2.Enabled = False
        txtSearch.Enabled = False
    End Sub

    Private Sub StudentsAll_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        pAdd1.Hide()
        pUpdate2.Hide()
        pQrcodes.Hide()
        txtID1.Clear()
        txtFName1.Clear()
        txtLName1.Clear()
        txtMName1.Clear()
        cbSection1.Text = ""
        cbYear1.Text = ""
        txtFName2.Clear()
        txtMName2.Clear()
        txtLName2.Clear()
        txtID2.Clear()
        cbYear2.Text = ""
        cbSection2.Text = ""
    End Sub

    Private Sub DataGridView2_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles DataGridView2.RowPostPaint
        Dim rowNumber As String = (e.RowIndex + 1).ToString()
        Dim rowHeaderBounds As New System.Drawing.Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y,
                                         DataGridView2.RowHeadersWidth - 4, e.RowBounds.Height)

        Dim textPosition As New System.Drawing.PointF(rowHeaderBounds.X + (rowHeaderBounds.Width - TextRenderer.MeasureText(rowNumber, DataGridView2.RowHeadersDefaultCellStyle.Font).Width) / 2,
                                   rowHeaderBounds.Y + (rowHeaderBounds.Height - TextRenderer.MeasureText(rowNumber, DataGridView2.RowHeadersDefaultCellStyle.Font).Height) / 2)

        e.Graphics.DrawString(rowNumber, DataGridView2.RowHeadersDefaultCellStyle.Font, SystemBrushes.ControlText, textPosition)

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        pQrcodes.Hide()
        btnAdd.Enabled = True
        DataGridView2.Enabled = True
        txtSearch.Enabled = True
    End Sub
End Class