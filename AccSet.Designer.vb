<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AccSet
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
        Me.PanelAll = New System.Windows.Forms.Panel()
        Me.Nav = New System.Windows.Forms.Panel()
        Me.Pass = New System.Windows.Forms.Button()
        Me.Acc = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Nav.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelAll
        '
        Me.PanelAll.BackColor = System.Drawing.Color.White
        Me.PanelAll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelAll.Location = New System.Drawing.Point(674, 201)
        Me.PanelAll.Name = "PanelAll"
        Me.PanelAll.Size = New System.Drawing.Size(547, 364)
        Me.PanelAll.TabIndex = 19
        '
        'Nav
        '
        Me.Nav.BackColor = System.Drawing.Color.White
        Me.Nav.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Nav.Controls.Add(Me.Pass)
        Me.Nav.Controls.Add(Me.Acc)
        Me.Nav.Location = New System.Drawing.Point(415, 201)
        Me.Nav.Name = "Nav"
        Me.Nav.Size = New System.Drawing.Size(253, 364)
        Me.Nav.TabIndex = 17
        '
        'Pass
        '
        Me.Pass.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Pass.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Pass.FlatAppearance.BorderSize = 0
        Me.Pass.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Pass.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Pass.ForeColor = System.Drawing.Color.White
        Me.Pass.Location = New System.Drawing.Point(61, 213)
        Me.Pass.Name = "Pass"
        Me.Pass.Size = New System.Drawing.Size(133, 48)
        Me.Pass.TabIndex = 9
        Me.Pass.Text = "PASSCODE"
        Me.Pass.UseVisualStyleBackColor = False
        '
        'Acc
        '
        Me.Acc.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(4, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.Acc.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Acc.FlatAppearance.BorderSize = 0
        Me.Acc.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Acc.Font = New System.Drawing.Font("Dubai", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Acc.ForeColor = System.Drawing.Color.White
        Me.Acc.Location = New System.Drawing.Point(61, 92)
        Me.Acc.Name = "Acc"
        Me.Acc.Size = New System.Drawing.Size(133, 48)
        Me.Acc.TabIndex = 8
        Me.Acc.Text = "ACCOUNT"
        Me.Acc.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Dubai", 19.8!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(627, 45)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(329, 55)
        Me.Label2.TabIndex = 20
        Me.Label2.Text = "ACCOUNT SETTINGS"
        '
        'AccSet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1532, 700)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.PanelAll)
        Me.Controls.Add(Me.Nav)
        Me.Name = "AccSet"
        Me.Text = "AccSet"
        Me.Nav.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PanelAll As Panel
    Friend WithEvents Nav As Panel
    Friend WithEvents Pass As Button
    Friend WithEvents Acc As Button
    Friend WithEvents Label2 As Label
End Class
