<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UpPas
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.txtOP = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtRNP = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtNP = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(208, 284)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(133, 48)
        Me.btnSave.TabIndex = 12
        Me.btnSave.Text = "SAVE"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'txtOP
        '
        Me.txtOP.BackColor = System.Drawing.Color.LightGray
        Me.txtOP.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtOP.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOP.Location = New System.Drawing.Point(210, 51)
        Me.txtOP.Multiline = True
        Me.txtOP.Name = "txtOP"
        Me.txtOP.PasswordChar = Global.Microsoft.VisualBasic.ChrW(46)
        Me.txtOP.Size = New System.Drawing.Size(198, 39)
        Me.txtOP.TabIndex = 13
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.White
        Me.Label2.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(90, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(108, 29)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = "Old Passcode"
        '
        'txtRNP
        '
        Me.txtRNP.BackColor = System.Drawing.Color.LightGray
        Me.txtRNP.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtRNP.Font = New System.Drawing.Font("Dubai", 12.0!)
        Me.txtRNP.Location = New System.Drawing.Point(210, 214)
        Me.txtRNP.Multiline = True
        Me.txtRNP.Name = "txtRNP"
        Me.txtRNP.PasswordChar = Global.Microsoft.VisualBasic.ChrW(46)
        Me.txtRNP.Size = New System.Drawing.Size(198, 39)
        Me.txtRNP.TabIndex = 15
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.White
        Me.Label3.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(90, 183)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(174, 29)
        Me.Label3.TabIndex = 23
        Me.Label3.Text = "Re-type New Passcode"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Dubai", 10.2!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(90, 104)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(115, 29)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "New Passcode"
        '
        'txtNP
        '
        Me.txtNP.BackColor = System.Drawing.Color.LightGray
        Me.txtNP.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtNP.Font = New System.Drawing.Font("Dubai", 12.0!)
        Me.txtNP.Location = New System.Drawing.Point(210, 133)
        Me.txtNP.Multiline = True
        Me.txtNP.Name = "txtNP"
        Me.txtNP.PasswordChar = Global.Microsoft.VisualBasic.ChrW(46)
        Me.txtNP.Size = New System.Drawing.Size(198, 39)
        Me.txtNP.TabIndex = 14
        '
        'UpPas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(550, 366)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtRNP)
        Me.Controls.Add(Me.txtNP)
        Me.Controls.Add(Me.txtOP)
        Me.Controls.Add(Me.btnSave)
        Me.Name = "UpPas"
        Me.Text = "UpPas"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnSave As Button
    Friend WithEvents txtOP As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtRNP As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtNP As TextBox
End Class
