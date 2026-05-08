<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MySub
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pMain = New System.Windows.Forms.Panel()
        Me.pAdd1 = New System.Windows.Forms.Panel()
        Me.cbSubname1 = New System.Windows.Forms.ComboBox()
        Me.ID = New System.Windows.Forms.Label()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.txtRoom1 = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtTime1 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtDay1 = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cbSection1 = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cbYear1 = New System.Windows.Forms.ComboBox()
        Me.btnCancel1 = New System.Windows.Forms.Button()
        Me.btnAdd1 = New System.Windows.Forms.Button()
        Me.pUp2 = New System.Windows.Forms.Panel()
        Me.cbSubname2 = New System.Windows.Forms.ComboBox()
        Me.btnUp2 = New System.Windows.Forms.Button()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtRoom2 = New System.Windows.Forms.TextBox()
        Me.btnDel2 = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtTime2 = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtDay2 = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.cbSection2 = New System.Windows.Forms.ComboBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.cbYear2 = New System.Windows.Forms.ComboBox()
        Me.btnCancel2 = New System.Windows.Forms.Button()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.DataGridView3 = New System.Windows.Forms.DataGridView()
        Me.Manage = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.Action = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.pMain.SuspendLayout()
        Me.pAdd1.SuspendLayout()
        Me.pUp2.SuspendLayout()
        CType(Me.DataGridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pMain
        '
        Me.pMain.AutoScroll = True
        Me.pMain.BackColor = System.Drawing.Color.White
        Me.pMain.Controls.Add(Me.pAdd1)
        Me.pMain.Controls.Add(Me.pUp2)
        Me.pMain.Controls.Add(Me.DataGridView3)
        Me.pMain.Controls.Add(Me.Label2)
        Me.pMain.Controls.Add(Me.btnAdd)
        Me.pMain.Location = New System.Drawing.Point(0, 0)
        Me.pMain.Name = "pMain"
        Me.pMain.Size = New System.Drawing.Size(1542, 709)
        Me.pMain.TabIndex = 0
        '
        'pAdd1
        '
        Me.pAdd1.BackColor = System.Drawing.Color.White
        Me.pAdd1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pAdd1.Controls.Add(Me.cbSubname1)
        Me.pAdd1.Controls.Add(Me.ID)
        Me.pAdd1.Controls.Add(Me.Label31)
        Me.pAdd1.Controls.Add(Me.txtRoom1)
        Me.pAdd1.Controls.Add(Me.Label7)
        Me.pAdd1.Controls.Add(Me.txtTime1)
        Me.pAdd1.Controls.Add(Me.Label6)
        Me.pAdd1.Controls.Add(Me.txtDay1)
        Me.pAdd1.Controls.Add(Me.Label4)
        Me.pAdd1.Controls.Add(Me.cbSection1)
        Me.pAdd1.Controls.Add(Me.Label1)
        Me.pAdd1.Controls.Add(Me.cbYear1)
        Me.pAdd1.Controls.Add(Me.btnCancel1)
        Me.pAdd1.Controls.Add(Me.btnAdd1)
        Me.pAdd1.Location = New System.Drawing.Point(394, 250)
        Me.pAdd1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pAdd1.Name = "pAdd1"
        Me.pAdd1.Size = New System.Drawing.Size(820, 377)
        Me.pAdd1.TabIndex = 34
        '
        'cbSubname1
        '
        Me.cbSubname1.BackColor = System.Drawing.Color.LightGray
        Me.cbSubname1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbSubname1.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.cbSubname1.FormattingEnabled = True
        Me.cbSubname1.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Me.cbSubname1.Location = New System.Drawing.Point(168, 63)
        Me.cbSubname1.Name = "cbSubname1"
        Me.cbSubname1.Size = New System.Drawing.Size(297, 37)
        Me.cbSubname1.TabIndex = 44
        '
        'ID
        '
        Me.ID.AutoSize = True
        Me.ID.BackColor = System.Drawing.Color.Transparent
        Me.ID.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.ID.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ID.Location = New System.Drawing.Point(236, 31)
        Me.ID.Name = "ID"
        Me.ID.Size = New System.Drawing.Size(113, 29)
        Me.ID.TabIndex = 43
        Me.ID.Text = "Subject Name"
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.BackColor = System.Drawing.Color.Transparent
        Me.Label31.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label31.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label31.Location = New System.Drawing.Point(212, 283)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(118, 29)
        Me.Label31.TabIndex = 41
        Me.Label31.Text = "Room Number"
        '
        'txtRoom1
        '
        Me.txtRoom1.BackColor = System.Drawing.Color.LightGray
        Me.txtRoom1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRoom1.Font = New System.Drawing.Font("Dubai", 10.2!)
        Me.txtRoom1.Location = New System.Drawing.Point(241, 314)
        Me.txtRoom1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtRoom1.Multiline = True
        Me.txtRoom1.Name = "txtRoom1"
        Me.txtRoom1.Size = New System.Drawing.Size(168, 27)
        Me.txtRoom1.TabIndex = 40
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(449, 208)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(49, 29)
        Me.Label7.TabIndex = 37
        Me.Label7.Text = "Time"
        '
        'txtTime1
        '
        Me.txtTime1.BackColor = System.Drawing.Color.LightGray
        Me.txtTime1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTime1.Font = New System.Drawing.Font("Dubai", 10.2!)
        Me.txtTime1.Location = New System.Drawing.Point(385, 239)
        Me.txtTime1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtTime1.Multiline = True
        Me.txtTime1.Name = "txtTime1"
        Me.txtTime1.Size = New System.Drawing.Size(168, 27)
        Me.txtTime1.TabIndex = 36
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(449, 118)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(41, 29)
        Me.Label6.TabIndex = 35
        Me.Label6.Text = "Day"
        '
        'txtDay1
        '
        Me.txtDay1.BackColor = System.Drawing.Color.LightGray
        Me.txtDay1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtDay1.Font = New System.Drawing.Font("Dubai", 10.2!)
        Me.txtDay1.Location = New System.Drawing.Point(385, 152)
        Me.txtDay1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtDay1.Multiline = True
        Me.txtDay1.Name = "txtDay1"
        Me.txtDay1.Size = New System.Drawing.Size(168, 27)
        Me.txtDay1.TabIndex = 34
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(114, 197)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(67, 29)
        Me.Label4.TabIndex = 31
        Me.Label4.Text = "Section"
        '
        'cbSection1
        '
        Me.cbSection1.BackColor = System.Drawing.Color.LightGray
        Me.cbSection1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbSection1.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbSection1.FormattingEnabled = True
        Me.cbSection1.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Me.cbSection1.Location = New System.Drawing.Point(65, 229)
        Me.cbSection1.Name = "cbSection1"
        Me.cbSection1.Size = New System.Drawing.Size(168, 37)
        Me.cbSection1.TabIndex = 30
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(127, 111)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 29)
        Me.Label1.TabIndex = 29
        Me.Label1.Text = "Year"
        '
        'cbYear1
        '
        Me.cbYear1.BackColor = System.Drawing.Color.LightGray
        Me.cbYear1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbYear1.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.cbYear1.FormattingEnabled = True
        Me.cbYear1.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Me.cbYear1.Location = New System.Drawing.Point(65, 142)
        Me.cbYear1.Name = "cbYear1"
        Me.cbYear1.Size = New System.Drawing.Size(168, 37)
        Me.cbYear1.TabIndex = 28
        '
        'btnCancel1
        '
        Me.btnCancel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnCancel1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancel1.FlatAppearance.BorderSize = 0
        Me.btnCancel1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancel1.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancel1.ForeColor = System.Drawing.Color.White
        Me.btnCancel1.Location = New System.Drawing.Point(593, 250)
        Me.btnCancel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnCancel1.Name = "btnCancel1"
        Me.btnCancel1.Size = New System.Drawing.Size(133, 48)
        Me.btnCancel1.TabIndex = 11
        Me.btnCancel1.Text = "CANCEL"
        Me.btnCancel1.UseVisualStyleBackColor = False
        '
        'btnAdd1
        '
        Me.btnAdd1.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnAdd1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAdd1.FlatAppearance.BorderSize = 0
        Me.btnAdd1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd1.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd1.ForeColor = System.Drawing.Color.White
        Me.btnAdd1.Location = New System.Drawing.Point(593, 100)
        Me.btnAdd1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnAdd1.Name = "btnAdd1"
        Me.btnAdd1.Size = New System.Drawing.Size(133, 48)
        Me.btnAdd1.TabIndex = 10
        Me.btnAdd1.Text = "ADD"
        Me.btnAdd1.UseVisualStyleBackColor = False
        '
        'pUp2
        '
        Me.pUp2.BackColor = System.Drawing.Color.White
        Me.pUp2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pUp2.Controls.Add(Me.cbSubname2)
        Me.pUp2.Controls.Add(Me.btnUp2)
        Me.pUp2.Controls.Add(Me.Label15)
        Me.pUp2.Controls.Add(Me.txtRoom2)
        Me.pUp2.Controls.Add(Me.btnDel2)
        Me.pUp2.Controls.Add(Me.Label8)
        Me.pUp2.Controls.Add(Me.txtTime2)
        Me.pUp2.Controls.Add(Me.Label9)
        Me.pUp2.Controls.Add(Me.txtDay2)
        Me.pUp2.Controls.Add(Me.Label11)
        Me.pUp2.Controls.Add(Me.cbSection2)
        Me.pUp2.Controls.Add(Me.Label12)
        Me.pUp2.Controls.Add(Me.cbYear2)
        Me.pUp2.Controls.Add(Me.btnCancel2)
        Me.pUp2.Controls.Add(Me.Label14)
        Me.pUp2.Location = New System.Drawing.Point(394, 250)
        Me.pUp2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pUp2.Name = "pUp2"
        Me.pUp2.Size = New System.Drawing.Size(820, 377)
        Me.pUp2.TabIndex = 38
        '
        'cbSubname2
        '
        Me.cbSubname2.BackColor = System.Drawing.Color.LightGray
        Me.cbSubname2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbSubname2.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.cbSubname2.FormattingEnabled = True
        Me.cbSubname2.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Me.cbSubname2.Location = New System.Drawing.Point(41, 56)
        Me.cbSubname2.Name = "cbSubname2"
        Me.cbSubname2.Size = New System.Drawing.Size(346, 37)
        Me.cbSubname2.TabIndex = 53
        '
        'btnUp2
        '
        Me.btnUp2.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnUp2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUp2.FlatAppearance.BorderSize = 0
        Me.btnUp2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUp2.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnUp2.ForeColor = System.Drawing.Color.White
        Me.btnUp2.Location = New System.Drawing.Point(593, 103)
        Me.btnUp2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnUp2.Name = "btnUp2"
        Me.btnUp2.Size = New System.Drawing.Size(133, 48)
        Me.btnUp2.TabIndex = 52
        Me.btnUp2.Text = "Update"
        Me.btnUp2.UseVisualStyleBackColor = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(352, 270)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(118, 29)
        Me.Label15.TabIndex = 51
        Me.Label15.Text = "Room Number"
        '
        'txtRoom2
        '
        Me.txtRoom2.BackColor = System.Drawing.Color.LightGray
        Me.txtRoom2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRoom2.Font = New System.Drawing.Font("Dubai", 10.2!)
        Me.txtRoom2.Location = New System.Drawing.Point(331, 301)
        Me.txtRoom2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtRoom2.Multiline = True
        Me.txtRoom2.Name = "txtRoom2"
        Me.txtRoom2.Size = New System.Drawing.Size(168, 27)
        Me.txtRoom2.TabIndex = 50
        '
        'btnDel2
        '
        Me.btnDel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnDel2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDel2.FlatAppearance.BorderSize = 0
        Me.btnDel2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDel2.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnDel2.ForeColor = System.Drawing.Color.White
        Me.btnDel2.Location = New System.Drawing.Point(593, 187)
        Me.btnDel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnDel2.Name = "btnDel2"
        Me.btnDel2.Size = New System.Drawing.Size(133, 48)
        Me.btnDel2.TabIndex = 49
        Me.btnDel2.Text = "Delete"
        Me.btnDel2.UseVisualStyleBackColor = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(383, 200)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(49, 29)
        Me.Label8.TabIndex = 37
        Me.Label8.Text = "Time"
        '
        'txtTime2
        '
        Me.txtTime2.BackColor = System.Drawing.Color.LightGray
        Me.txtTime2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTime2.Font = New System.Drawing.Font("Dubai", 10.2!)
        Me.txtTime2.Location = New System.Drawing.Point(331, 231)
        Me.txtTime2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtTime2.Multiline = True
        Me.txtTime2.Name = "txtTime2"
        Me.txtTime2.Size = New System.Drawing.Size(168, 27)
        Me.txtTime2.TabIndex = 36
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(391, 119)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(41, 29)
        Me.Label9.TabIndex = 35
        Me.Label9.Text = "Day"
        '
        'txtDay2
        '
        Me.txtDay2.BackColor = System.Drawing.Color.LightGray
        Me.txtDay2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtDay2.Font = New System.Drawing.Font("Dubai", 10.2!)
        Me.txtDay2.Location = New System.Drawing.Point(331, 150)
        Me.txtDay2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtDay2.Multiline = True
        Me.txtDay2.Name = "txtDay2"
        Me.txtDay2.Size = New System.Drawing.Size(168, 27)
        Me.txtDay2.TabIndex = 34
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label11.Location = New System.Drawing.Point(83, 260)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(67, 29)
        Me.Label11.TabIndex = 31
        Me.Label11.Text = "Section"
        '
        'cbSection2
        '
        Me.cbSection2.BackColor = System.Drawing.Color.LightGray
        Me.cbSection2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbSection2.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbSection2.FormattingEnabled = True
        Me.cbSection2.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Me.cbSection2.Location = New System.Drawing.Point(41, 291)
        Me.cbSection2.Name = "cbSection2"
        Me.cbSection2.Size = New System.Drawing.Size(168, 37)
        Me.cbSection2.TabIndex = 30
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label12.Location = New System.Drawing.Point(93, 148)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(47, 29)
        Me.Label12.TabIndex = 29
        Me.Label12.Text = "Year"
        '
        'cbYear2
        '
        Me.cbYear2.BackColor = System.Drawing.Color.LightGray
        Me.cbYear2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbYear2.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.cbYear2.FormattingEnabled = True
        Me.cbYear2.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Me.cbYear2.Location = New System.Drawing.Point(41, 178)
        Me.cbYear2.Name = "cbYear2"
        Me.cbYear2.Size = New System.Drawing.Size(168, 37)
        Me.cbYear2.TabIndex = 28
        '
        'btnCancel2
        '
        Me.btnCancel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnCancel2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancel2.FlatAppearance.BorderSize = 0
        Me.btnCancel2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancel2.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancel2.ForeColor = System.Drawing.Color.White
        Me.btnCancel2.Location = New System.Drawing.Point(593, 270)
        Me.btnCancel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnCancel2.Name = "btnCancel2"
        Me.btnCancel2.Size = New System.Drawing.Size(133, 48)
        Me.btnCancel2.TabIndex = 11
        Me.btnCancel2.Text = "Cancel"
        Me.btnCancel2.UseVisualStyleBackColor = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(64, 24)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(113, 29)
        Me.Label14.TabIndex = 21
        Me.Label14.Text = "Subject Name"
        '
        'DataGridView3
        '
        Me.DataGridView3.AllowUserToAddRows = False
        Me.DataGridView3.AllowUserToDeleteRows = False
        Me.DataGridView3.AllowUserToOrderColumns = True
        Me.DataGridView3.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView3.BackgroundColor = System.Drawing.Color.White
        Me.DataGridView3.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView3.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        Me.DataGridView3.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.Padding = New System.Windows.Forms.Padding(1)
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Blue
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView3.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView3.ColumnHeadersHeight = 40
        Me.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView3.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Manage, Me.Action})
        Me.DataGridView3.EnableHeadersVisualStyles = False
        Me.DataGridView3.GridColor = System.Drawing.Color.White
        Me.DataGridView3.Location = New System.Drawing.Point(30, 130)
        Me.DataGridView3.Name = "DataGridView3"
        Me.DataGridView3.ReadOnly = True
        Me.DataGridView3.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.DataGridView3.RowHeadersWidth = 50
        Me.DataGridView3.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle4.Padding = New System.Windows.Forms.Padding(1)
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Blue
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView3.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridView3.RowTemplate.DefaultCellStyle.Padding = New System.Windows.Forms.Padding(1)
        Me.DataGridView3.RowTemplate.Height = 40
        Me.DataGridView3.Size = New System.Drawing.Size(1475, 515)
        Me.DataGridView3.TabIndex = 2
        '
        'Manage
        '
        Me.Manage.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Manage.DataPropertyName = "btnGo"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Dubai", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Manage.DefaultCellStyle = DataGridViewCellStyle2
        Me.Manage.HeaderText = "Students"
        Me.Manage.MinimumWidth = 6
        Me.Manage.Name = "Manage"
        Me.Manage.ReadOnly = True
        Me.Manage.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Manage.Text = "View"
        Me.Manage.UseColumnTextForButtonValue = True
        Me.Manage.Width = 125
        '
        'Action
        '
        Me.Action.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.Green
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Dubai", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.YellowGreen
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White
        Me.Action.DefaultCellStyle = DataGridViewCellStyle3
        Me.Action.HeaderText = "Action"
        Me.Action.MinimumWidth = 6
        Me.Action.Name = "Action"
        Me.Action.ReadOnly = True
        Me.Action.Text = "Update/Delete"
        Me.Action.UseColumnTextForButtonValue = True
        Me.Action.Width = 125
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Dubai", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(660, 3)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(184, 55)
        Me.Label2.TabIndex = 30
        Me.Label2.Text = "SCHEDULE"
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAdd.FlatAppearance.BorderSize = 0
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.Color.White
        Me.btnAdd.Location = New System.Drawing.Point(1322, 63)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(102, 48)
        Me.btnAdd.TabIndex = 31
        Me.btnAdd.Text = "ADD"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'MySub
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1532, 700)
        Me.Controls.Add(Me.pMain)
        Me.Name = "MySub"
        Me.Text = "NavSub"
        Me.pMain.ResumeLayout(False)
        Me.pMain.PerformLayout()
        Me.pAdd1.ResumeLayout(False)
        Me.pAdd1.PerformLayout()
        Me.pUp2.ResumeLayout(False)
        Me.pUp2.PerformLayout()
        CType(Me.DataGridView3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pMain As Panel
    Friend WithEvents DataGridView3 As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents btnAdd As Button
    Friend WithEvents pUp2 As Panel
    Friend WithEvents Label8 As Label
    Friend WithEvents txtTime2 As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtDay2 As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents cbSection2 As ComboBox
    Friend WithEvents Label12 As Label
    Friend WithEvents cbYear2 As ComboBox
    Friend WithEvents btnCancel2 As Button
    Friend WithEvents Label14 As Label
    Friend WithEvents btnDel2 As Button
    Friend WithEvents Label15 As Label
    Friend WithEvents txtRoom2 As TextBox
    Friend WithEvents btnUp2 As Button
    Friend WithEvents pAdd1 As Panel
    Friend WithEvents cbSubname1 As ComboBox
    Friend WithEvents ID As Label
    Friend WithEvents Label31 As Label
    Friend WithEvents txtRoom1 As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtTime1 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtDay1 As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cbSection1 As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cbYear1 As ComboBox
    Friend WithEvents btnCancel1 As Button
    Friend WithEvents btnAdd1 As Button
    Friend WithEvents cbSubname2 As ComboBox
    Friend WithEvents Manage As DataGridViewButtonColumn
    Friend WithEvents Action As DataGridViewButtonColumn
End Class
