Public Class Scroll
    Inherits VScrollBar

    Public Sub New()
        Me.BackColor = Color.FromArgb(3, 4, 94)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
    End Sub
End Class
