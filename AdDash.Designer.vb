<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AdDash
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AdDash))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pChangepass = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtRNP = New System.Windows.Forms.TextBox()
        Me.txtNP = New System.Windows.Forms.TextBox()
        Me.txtOP = New System.Windows.Forms.TextBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnSetting = New System.Windows.Forms.PictureBox()
        Me.btnStudent = New System.Windows.Forms.Button()
        Me.btnHome = New System.Windows.Forms.Button()
        Me.AccS1 = New System.Windows.Forms.PictureBox()
        Me.lblAdName = New System.Windows.Forms.Label()
        Me.btnInstruct = New System.Windows.Forms.Button()
        Me.pChange = New System.Windows.Forms.Panel()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.btnChangepass = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PanelAll = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.pChangepass.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.btnSetting, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccS1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pChange.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelAll.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.pChangepass)
        Me.Panel1.Controls.Add(Me.Panel3)
        Me.Panel1.Controls.Add(Me.pChange)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.PanelAll)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Location = New System.Drawing.Point(-9, -7)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1556, 921)
        Me.Panel1.TabIndex = 0
        '
        'pChangepass
        '
        Me.pChangepass.BackColor = System.Drawing.Color.White
        Me.pChangepass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pChangepass.Controls.Add(Me.Label5)
        Me.pChangepass.Controls.Add(Me.Label8)
        Me.pChangepass.Controls.Add(Me.Label9)
        Me.pChangepass.Controls.Add(Me.txtRNP)
        Me.pChangepass.Controls.Add(Me.txtNP)
        Me.pChangepass.Controls.Add(Me.txtOP)
        Me.pChangepass.Controls.Add(Me.btnSave)
        Me.pChangepass.Location = New System.Drawing.Point(1046, 182)
        Me.pChangepass.Name = "pChangepass"
        Me.pChangepass.Size = New System.Drawing.Size(362, 406)
        Me.pChangepass.TabIndex = 47
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.White
        Me.Label5.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(22, 36)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(111, 29)
        Me.Label5.TabIndex = 32
        Me.Label5.Text = "Old Password"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.White
        Me.Label8.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(22, 126)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(118, 29)
        Me.Label8.TabIndex = 31
        Me.Label8.Text = "New Password"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.White
        Me.Label9.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(22, 219)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(177, 29)
        Me.Label9.TabIndex = 30
        Me.Label9.Text = "Re-type New Password"
        '
        'txtRNP
        '
        Me.txtRNP.BackColor = System.Drawing.Color.LightGray
        Me.txtRNP.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRNP.Font = New System.Drawing.Font("Dubai", 12.0!)
        Me.txtRNP.Location = New System.Drawing.Point(91, 251)
        Me.txtRNP.Multiline = True
        Me.txtRNP.Name = "txtRNP"
        Me.txtRNP.PasswordChar = Global.Microsoft.VisualBasic.ChrW(46)
        Me.txtRNP.Size = New System.Drawing.Size(187, 39)
        Me.txtRNP.TabIndex = 29
        '
        'txtNP
        '
        Me.txtNP.BackColor = System.Drawing.Color.LightGray
        Me.txtNP.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtNP.Font = New System.Drawing.Font("Dubai", 12.0!)
        Me.txtNP.Location = New System.Drawing.Point(91, 158)
        Me.txtNP.Multiline = True
        Me.txtNP.Name = "txtNP"
        Me.txtNP.PasswordChar = Global.Microsoft.VisualBasic.ChrW(46)
        Me.txtNP.Size = New System.Drawing.Size(187, 39)
        Me.txtNP.TabIndex = 28
        '
        'txtOP
        '
        Me.txtOP.BackColor = System.Drawing.Color.LightGray
        Me.txtOP.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtOP.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOP.Location = New System.Drawing.Point(91, 68)
        Me.txtOP.Multiline = True
        Me.txtOP.Name = "txtOP"
        Me.txtOP.PasswordChar = Global.Microsoft.VisualBasic.ChrW(46)
        Me.txtOP.Size = New System.Drawing.Size(187, 39)
        Me.txtOP.TabIndex = 27
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(120, 332)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(133, 48)
        Me.btnSave.TabIndex = 26
        Me.btnSave.Text = "SAVE"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Panel3.Controls.Add(Me.btnSetting)
        Me.Panel3.Controls.Add(Me.btnStudent)
        Me.Panel3.Controls.Add(Me.btnHome)
        Me.Panel3.Controls.Add(Me.AccS1)
        Me.Panel3.Controls.Add(Me.lblAdName)
        Me.Panel3.Controls.Add(Me.btnInstruct)
        Me.Panel3.Location = New System.Drawing.Point(8, 122)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1545, 54)
        Me.Panel3.TabIndex = 38
        '
        'btnSetting
        '
        Me.btnSetting.BackColor = System.Drawing.Color.Transparent
        Me.btnSetting.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSetting.Image = CType(resources.GetObject("btnSetting.Image"), System.Drawing.Image)
        Me.btnSetting.Location = New System.Drawing.Point(1386, 8)
        Me.btnSetting.Name = "btnSetting"
        Me.btnSetting.Size = New System.Drawing.Size(35, 39)
        Me.btnSetting.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnSetting.TabIndex = 36
        Me.btnSetting.TabStop = False
        '
        'btnStudent
        '
        Me.btnStudent.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnStudent.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStudent.FlatAppearance.BorderSize = 0
        Me.btnStudent.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.btnStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStudent.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStudent.ForeColor = System.Drawing.Color.White
        Me.btnStudent.Location = New System.Drawing.Point(436, 0)
        Me.btnStudent.Name = "btnStudent"
        Me.btnStudent.Size = New System.Drawing.Size(198, 54)
        Me.btnStudent.TabIndex = 35
        Me.btnStudent.Text = "Students"
        Me.btnStudent.UseVisualStyleBackColor = False
        '
        'btnHome
        '
        Me.btnHome.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnHome.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHome.FlatAppearance.BorderSize = 0
        Me.btnHome.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHome.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHome.ForeColor = System.Drawing.Color.White
        Me.btnHome.Location = New System.Drawing.Point(32, 0)
        Me.btnHome.Name = "btnHome"
        Me.btnHome.Size = New System.Drawing.Size(198, 54)
        Me.btnHome.TabIndex = 32
        Me.btnHome.Text = "Home"
        Me.btnHome.UseVisualStyleBackColor = False
        '
        'AccS1
        '
        Me.AccS1.BackColor = System.Drawing.Color.Transparent
        Me.AccS1.Image = CType(resources.GetObject("AccS1.Image"), System.Drawing.Image)
        Me.AccS1.Location = New System.Drawing.Point(1038, -5)
        Me.AccS1.Name = "AccS1"
        Me.AccS1.Size = New System.Drawing.Size(62, 54)
        Me.AccS1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.AccS1.TabIndex = 23
        Me.AccS1.TabStop = False
        '
        'lblAdName
        '
        Me.lblAdName.AutoSize = True
        Me.lblAdName.BackColor = System.Drawing.Color.Transparent
        Me.lblAdName.Font = New System.Drawing.Font("Dubai", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAdName.ForeColor = System.Drawing.Color.White
        Me.lblAdName.Location = New System.Drawing.Point(1100, 8)
        Me.lblAdName.Name = "lblAdName"
        Me.lblAdName.Size = New System.Drawing.Size(80, 40)
        Me.lblAdName.TabIndex = 24
        Me.lblAdName.Text = "Admin"
        '
        'btnInstruct
        '
        Me.btnInstruct.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnInstruct.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInstruct.FlatAppearance.BorderSize = 0
        Me.btnInstruct.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(54, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.btnInstruct.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInstruct.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInstruct.ForeColor = System.Drawing.Color.White
        Me.btnInstruct.Location = New System.Drawing.Point(234, 0)
        Me.btnInstruct.Name = "btnInstruct"
        Me.btnInstruct.Size = New System.Drawing.Size(198, 54)
        Me.btnInstruct.TabIndex = 21
        Me.btnInstruct.Text = "Faculty"
        Me.btnInstruct.UseVisualStyleBackColor = False
        '
        'pChange
        '
        Me.pChange.BackColor = System.Drawing.Color.White
        Me.pChange.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pChange.Controls.Add(Me.btnLogout)
        Me.pChange.Controls.Add(Me.PictureBox3)
        Me.pChange.Controls.Add(Me.btnChangepass)
        Me.pChange.Location = New System.Drawing.Point(1046, 182)
        Me.pChange.Name = "pChange"
        Me.pChange.Size = New System.Drawing.Size(362, 173)
        Me.pChange.TabIndex = 46
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.White
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogout.ForeColor = System.Drawing.Color.Black
        Me.btnLogout.Location = New System.Drawing.Point(1, 105)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(356, 50)
        Me.btnLogout.TabIndex = 28
        Me.btnLogout.Text = "Log out"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'PictureBox3
        '
        Me.PictureBox3.BackColor = System.Drawing.Color.White
        Me.PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), System.Drawing.Image)
        Me.PictureBox3.Location = New System.Drawing.Point(27, 28)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(39, 37)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox3.TabIndex = 27
        Me.PictureBox3.TabStop = False
        '
        'btnChangepass
        '
        Me.btnChangepass.BackColor = System.Drawing.Color.White
        Me.btnChangepass.FlatAppearance.BorderSize = 0
        Me.btnChangepass.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChangepass.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangepass.ForeColor = System.Drawing.Color.Black
        Me.btnChangepass.Location = New System.Drawing.Point(1, 24)
        Me.btnChangepass.Name = "btnChangepass"
        Me.btnChangepass.Size = New System.Drawing.Size(356, 50)
        Me.btnChangepass.TabIndex = 26
        Me.btnChangepass.Text = "Change Password"
        Me.btnChangepass.UseVisualStyleBackColor = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.PictureBox1)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1550, 122)
        Me.Panel2.TabIndex = 37
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(21, 7)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(113, 115)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 42
        Me.PictureBox1.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Freestyle Script", 19.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(139, 67)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(260, 40)
        Me.Label3.TabIndex = 41
        Me.Label3.Text = "College of Computer Studies"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Impact", 22.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(138, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(191, 46)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "PHCP - AMS"
        '
        'PanelAll
        '
        Me.PanelAll.BackColor = System.Drawing.Color.White
        Me.PanelAll.Controls.Add(Me.Label6)
        Me.PanelAll.Controls.Add(Me.Label4)
        Me.PanelAll.Controls.Add(Me.PictureBox2)
        Me.PanelAll.Controls.Add(Me.Label7)
        Me.PanelAll.Location = New System.Drawing.Point(3, 225)
        Me.PanelAll.Name = "PanelAll"
        Me.PanelAll.Size = New System.Drawing.Size(1553, 693)
        Me.PanelAll.TabIndex = 20
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Freestyle Script", 22.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(932, 395)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(303, 45)
        Me.Label6.TabIndex = 45
        Me.Label6.Text = "College of Computer Studies"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Impact", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(801, 309)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(558, 48)
        Me.Label4.TabIndex = 44
        Me.Label4.Text = "ATTENDANCE MONITORING SYSTEM"
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(162, 93)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(425, 454)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 42
        Me.PictureBox2.TabStop = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Impact", 25.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(718, 211)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(708, 53)
        Me.Label7.TabIndex = 43
        Me.Label7.Text = "PERPETUAL HELP COLLEGE OF PANGASINAN"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(552, 225)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(317, 39)
        Me.Label2.TabIndex = 17
        Me.Label2.Text = "WELCOME ADMIN1"
        '
        'AdDash
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1540, 907)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "AdDash"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Admin Dashboard"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pChangepass.ResumeLayout(False)
        Me.pChangepass.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.btnSetting, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccS1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pChange.ResumeLayout(False)
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelAll.ResumeLayout(False)
        Me.PanelAll.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents btnInstruct As Button
    Friend WithEvents lblAdName As Label
    Friend WithEvents AccS1 As PictureBox
    Friend WithEvents PanelAll As Panel
    Friend WithEvents btnHome As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label7 As Label
    Friend WithEvents btnStudent As Button
    Friend WithEvents btnSetting As PictureBox
    Friend WithEvents pChange As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents btnChangepass As Button
    Friend WithEvents pChangepass As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtRNP As TextBox
    Friend WithEvents txtNP As TextBox
    Friend WithEvents txtOP As TextBox
    Friend WithEvents btnSave As Button
End Class
