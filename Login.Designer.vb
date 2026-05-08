<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Login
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        Me.PanelContainer = New System.Windows.Forms.Panel()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.btnLIn = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.rbVision = New System.Windows.Forms.RadioButton()
        Me.rbMission = New System.Windows.Forms.RadioButton()
        Me.rbAbout = New System.Windows.Forms.RadioButton()
        Me.RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.PanelAll = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.TandD = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnX = New System.Windows.Forms.Button()
        Me.txtPcode = New System.Windows.Forms.TextBox()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.PanelContainer.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelContainer
        '
        Me.PanelContainer.BackColor = System.Drawing.Color.White
        Me.PanelContainer.Controls.Add(Me.LinkLabel1)
        Me.PanelContainer.Controls.Add(Me.btnLIn)
        Me.PanelContainer.Controls.Add(Me.Panel1)
        Me.PanelContainer.Controls.Add(Me.btnX)
        Me.PanelContainer.Controls.Add(Me.txtPcode)
        Me.PanelContainer.Controls.Add(Me.txtID)
        Me.PanelContainer.Controls.Add(Me.PictureBox2)
        Me.PanelContainer.ForeColor = System.Drawing.Color.Coral
        Me.PanelContainer.Location = New System.Drawing.Point(-7, -3)
        Me.PanelContainer.Margin = New System.Windows.Forms.Padding(4)
        Me.PanelContainer.Name = "PanelContainer"
        Me.PanelContainer.Size = New System.Drawing.Size(1555, 918)
        Me.PanelContainer.TabIndex = 0
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Location = New System.Drawing.Point(1101, 561)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(122, 17)
        Me.LinkLabel1.TabIndex = 25
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "Forgot Password?"
        '
        'btnLIn
        '
        Me.btnLIn.BackColor = System.Drawing.Color.Transparent
        Me.btnLIn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLIn.FlatAppearance.BorderColor = System.Drawing.Color.Red
        Me.btnLIn.FlatAppearance.BorderSize = 0
        Me.btnLIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLIn.Font = New System.Drawing.Font("Dubai", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLIn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnLIn.Location = New System.Drawing.Point(1101, 636)
        Me.btnLIn.Name = "btnLIn"
        Me.btnLIn.Size = New System.Drawing.Size(291, 69)
        Me.btnLIn.TabIndex = 4
        Me.btnLIn.Text = "LOGIN"
        Me.btnLIn.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Panel1.Controls.Add(Me.rbVision)
        Me.Panel1.Controls.Add(Me.rbMission)
        Me.Panel1.Controls.Add(Me.rbAbout)
        Me.Panel1.Controls.Add(Me.RadioButton1)
        Me.Panel1.Controls.Add(Me.PanelAll)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.TandD)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Location = New System.Drawing.Point(3, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(903, 920)
        Me.Panel1.TabIndex = 24
        '
        'rbVision
        '
        Me.rbVision.AutoSize = True
        Me.rbVision.ForeColor = System.Drawing.Color.White
        Me.rbVision.Location = New System.Drawing.Point(482, 735)
        Me.rbVision.Name = "rbVision"
        Me.rbVision.Size = New System.Drawing.Size(67, 21)
        Me.rbVision.TabIndex = 53
        Me.rbVision.TabStop = True
        Me.rbVision.Text = "Vision"
        Me.rbVision.UseVisualStyleBackColor = True
        '
        'rbMission
        '
        Me.rbMission.AutoSize = True
        Me.rbMission.ForeColor = System.Drawing.Color.White
        Me.rbMission.Location = New System.Drawing.Point(394, 735)
        Me.rbMission.Name = "rbMission"
        Me.rbMission.Size = New System.Drawing.Size(76, 21)
        Me.rbMission.TabIndex = 52
        Me.rbMission.TabStop = True
        Me.rbMission.Text = "Mission"
        Me.rbMission.UseVisualStyleBackColor = True
        '
        'rbAbout
        '
        Me.rbAbout.AutoSize = True
        Me.rbAbout.ForeColor = System.Drawing.Color.White
        Me.rbAbout.Location = New System.Drawing.Point(312, 735)
        Me.rbAbout.Name = "rbAbout"
        Me.rbAbout.Size = New System.Drawing.Size(66, 21)
        Me.rbAbout.TabIndex = 51
        Me.rbAbout.TabStop = True
        Me.rbAbout.Text = "About"
        Me.rbAbout.UseVisualStyleBackColor = True
        '
        'RadioButton1
        '
        Me.RadioButton1.AutoSize = True
        Me.RadioButton1.Location = New System.Drawing.Point(-15, -16)
        Me.RadioButton1.Name = "RadioButton1"
        Me.RadioButton1.Size = New System.Drawing.Size(115, 21)
        Me.RadioButton1.TabIndex = 50
        Me.RadioButton1.TabStop = True
        Me.RadioButton1.Text = "RadioButton1"
        Me.RadioButton1.UseVisualStyleBackColor = True
        '
        'PanelAll
        '
        Me.PanelAll.AutoScroll = True
        Me.PanelAll.Location = New System.Drawing.Point(81, 294)
        Me.PanelAll.Name = "PanelAll"
        Me.PanelAll.Size = New System.Drawing.Size(753, 435)
        Me.PanelAll.TabIndex = 49
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Dubai", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(596, 801)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(108, 51)
        Me.Label9.TabIndex = 48
        Me.Label9.Text = "Label2"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Freestyle Script", 19.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(175, 134)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(260, 40)
        Me.Label3.TabIndex = 40
        Me.Label3.Text = "College of Computer Studies"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(56, 63)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(113, 127)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 38
        Me.PictureBox1.TabStop = False
        '
        'TandD
        '
        Me.TandD.AutoSize = True
        Me.TandD.BackColor = System.Drawing.Color.Transparent
        Me.TandD.Font = New System.Drawing.Font("Dubai", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TandD.ForeColor = System.Drawing.Color.White
        Me.TandD.Location = New System.Drawing.Point(84, 801)
        Me.TandD.Name = "TandD"
        Me.TandD.Size = New System.Drawing.Size(108, 51)
        Me.TandD.TabIndex = 1
        Me.TandD.Text = "Label2"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Impact", 22.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(177, 88)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(223, 46)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "UPHCP - AMS"
        '
        'btnX
        '
        Me.btnX.BackColor = System.Drawing.Color.Transparent
        Me.btnX.FlatAppearance.BorderSize = 0
        Me.btnX.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnX.Font = New System.Drawing.Font("Century Gothic", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(186, Byte))
        Me.btnX.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnX.Location = New System.Drawing.Point(1483, 3)
        Me.btnX.Name = "btnX"
        Me.btnX.Size = New System.Drawing.Size(61, 46)
        Me.btnX.TabIndex = 23
        Me.btnX.Text = "X"
        Me.btnX.UseVisualStyleBackColor = False
        '
        'txtPcode
        '
        Me.txtPcode.BackColor = System.Drawing.Color.LightGray
        Me.txtPcode.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPcode.Font = New System.Drawing.Font("Dubai", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPcode.ForeColor = System.Drawing.Color.White
        Me.txtPcode.Location = New System.Drawing.Point(1101, 496)
        Me.txtPcode.MaxLength = 15
        Me.txtPcode.Multiline = True
        Me.txtPcode.Name = "txtPcode"
        Me.txtPcode.Size = New System.Drawing.Size(291, 40)
        Me.txtPcode.TabIndex = 19
        '
        'txtID
        '
        Me.txtID.BackColor = System.Drawing.Color.LightGray
        Me.txtID.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtID.Font = New System.Drawing.Font("Dubai", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtID.ForeColor = System.Drawing.Color.White
        Me.txtID.Location = New System.Drawing.Point(1101, 414)
        Me.txtID.MaxLength = 25
        Me.txtID.Multiline = True
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(291, 40)
        Me.txtID.TabIndex = 18
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(1168, 171)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(157, 148)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 13
        Me.PictureBox2.TabStop = False
        '
        'Timer1
        '
        '
        'Login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1540, 907)
        Me.Controls.Add(Me.PanelContainer)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "Login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LogIn"
        Me.PanelContainer.ResumeLayout(False)
        Me.PanelContainer.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelContainer As Panel
    Friend WithEvents btnLIn As Button
    Friend WithEvents TandD As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents txtID As TextBox
    Friend WithEvents txtPcode As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnX As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents PanelAll As Panel
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents rbVision As RadioButton
    Friend WithEvents rbMission As RadioButton
    Friend WithEvents rbAbout As RadioButton
    Friend WithEvents RadioButton1 As RadioButton
End Class
